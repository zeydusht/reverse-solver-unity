// One jigsaw cell, drawn like the web game's cellSVG (index.html):
//   white rim (shape scaled 1.088, 84% white), dark rim (scaled 1.032,
//   base darkened 50%), vertical gradient fill (base +44% light at the top,
//   -22% at the bottom), soft highlight at (30%, 18%) of the box, and the CSS
//   drop shadow under the whole thing.
//
// Geometry is a signed distance field in cell units: the cell is 0..100 on
// both axes (y down, like the SVG), tabs are circles of radius 18 centred 8
// units outside an edge, sockets the same circles 8 units inside.
//
// Per vertex:  uv0 = cell-unit position, uv1 = edge profile (U, R, D, L) with
//              +1 tab, -1 socket, 0 flat; uv2 = the cell's (x, y) on the board;
//              color = base colour (sRGB).
// Per piece (MaterialPropertyBlock): see Properties.
//
// Level image (PRODUCT.md G1): with _ImageMix > 0 the fill and the dark rim
// come from _Image at the point's place on the whole board, so tabs carry on
// the neighbour's picture like a real jigsaw. The white rim stays, the
// gradient and highlight are kept but softer, and contrast is eased a little,
// so tabs and sockets still read on any picture.
Shader "ReverseSolver/Piece"
{
    Properties
    {
        _PtToUnit ("Cell units per point", Float) = 1.6
        _Lift ("Lifted while dragged (0..1)", Float) = 0
        _Gray ("Pinned look (0..1)", Float) = 0
        _GlowColor ("Glow colour (sRGB)", Color) = (0.91, 0.40, 0.30, 1)
        _Glow ("Glow amount (0..1)", Float) = 0
        _Halo ("PM_127 lesson halo (0..1)", Float) = 0
        _Flash ("Brightness flash (0..1)", Float) = 0
        _Alpha ("Opacity", Float) = 1
        _Rim ("Outer rim colour (sRGB) and amount", Vector) = (1, 1, 1, 0.84)
        _SkinTex ("Codex piece body texture (tileable)", 2D) = "white" {}
        _SkinMix ("Body texture amount (0..1)", Float) = 0
        _KitOn ("Draw with the Codex piece kit (0/1)", Float) = 0
        _KitMask ("Kit masks, 9x9 atlas (alpha)", 2D) = "white" {}
        _KitOver ("Kit overlays, 9x9 atlas", 2D) = "black" {}
        _KitFlat ("Kit flat pieces, 9x9 atlas", 2D) = "white" {}
        _Image ("Board image (sRGB)", 2D) = "white" {}
        _BoardCells ("Board size in cells (w, h)", Vector) = (1, 1, 0, 0)
        _ImageMix ("Image amount (0..1)", Float) = 0
        _RvOn ("PM_84 dive: cuts drawn edge by edge (0/1)", Float) = 0
        _RvTime ("PM_84 dive: the drawing's clock (s)", Float) = 0
        _RvEdgeSec ("PM_84 dive: one cut's drawing time (s)", Float) = 0.55
        _RvLook ("PM_86 dive: the plain picture (0) .. the pieces' own look (1)", Float) = 1
        _RvRim ("PM_114 dive: the board's rim drawn, cells along each of its two pens", Float) = 1000
        _RvFast ("PM_115 dive: skip what the plain picture does not show", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            // Colours are authored in sRGB. In a Gamma project (ours, so blending
            // matches the browser's CSS) they go out as they are.
            float3 ToOutput(float3 c)
            {
            #ifdef UNITY_COLORSPACE_GAMMA
                return c;
            #else
                return SRGBToLinear(c);
            #endif
            }

            CBUFFER_START(UnityPerMaterial)
                float _PtToUnit, _Lift, _Gray, _Glow, _Flash, _Alpha, _ImageMix, _Halo;
                float4 _GlowColor, _BoardCells, _Image_ST, _Rim;
                float _SkinMix, _KitOn;
                float _RvOn, _RvTime, _RvEdgeSec, _RvLook, _RvRim, _RvFast;
                float4 _ImageH0, _ImageH1, _ImageH2;   // PM_90: the dive's pull back (rows of a homography, board uv -> picture uv)
                float _ImageWarp;
            CBUFFER_END
            float _RSEdge;   // global: 1 = the chosen thick dark navy edge on painted boards (2 = black, kept for tests)
            float _PieceVivid;   // PM_116 &renk=canli (global): the picture's own colours on the pieces, not eased
            TEXTURE2D(_KitMask); SAMPLER(sampler_KitMask);
            TEXTURE2D(_KitOver); SAMPLER(sampler_KitOver);
            TEXTURE2D(_KitFlat); SAMPLER(sampler_KitFlat);
            TEXTURE2D(_SkinTex);
            SAMPLER(sampler_SkinTex);
            TEXTURE2D(_Image);
            SAMPLER(sampler_Image);

            struct A { float4 pos : POSITION; float2 uv : TEXCOORD0; float4 edges : TEXCOORD1; float2 cell : TEXCOORD2; float4 starts : TEXCOORD3; float4 color : COLOR; };
            struct V { float4 pos : SV_POSITION; float2 p : TEXCOORD0; nointerpolation float4 edges : TEXCOORD1; nointerpolation float4 color : TEXCOORD2; nointerpolation float2 cell : TEXCOORD3; nointerpolation float4 starts : TEXCOORD4; };

            V vert(A i)
            {
                V o;
                o.pos = TransformObjectToHClip(i.pos.xyz);
                o.p = i.uv; o.edges = i.edges; o.color = i.color; o.cell = i.cell; o.starts = i.starts;
                return o;
            }

            static const float R = 18.0, OFF = 8.0;

            float sdBox(float2 p) { float2 d = abs(p - 50.0) - 50.0; return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0); }

            float sdPiece(float2 p, float4 e)
            {
                float d = sdBox(p);
                float2 tabC[4]  = { float2(50, -OFF), float2(100 + OFF, 50), float2(50, 100 + OFF), float2(-OFF, 50) };
                float2 sockC[4] = { float2(50,  OFF), float2(100 - OFF, 50), float2(50, 100 - OFF), float2( OFF, 50) };
                float ev[4] = { e.x, e.y, e.z, e.w };
                float cut = 1e5;
                [unroll] for (int k = 0; k < 4; k++)
                {
                    if (ev[k] > 0.5)  d = min(d, length(p - tabC[k]) - R);
                    if (ev[k] < -0.5) cut = min(cut, length(p - sockC[k]) - R);
                }
                return max(d, -cut);
            }

            /* PM_84: how much of the cut nearest p is drawn (0..1), a pen going along it by its length: straight to
               the neck, the long way round the tab's circle (the dive's Reveal polyline), straight to the end. Each
               side's start (s) is in `starts` (U, R, D, L); a shared side has the same start in both cells. */
            static const float HALF = 16.1245, A0 = -2.6810, ARCANG = 4.0627;   // sqrt(R^2-OFF^2); atan2(-OFF,-HALF); the long arc
            float RvSeam(float2 q, float4 e, float4 starts)
            {
                float4 d = abs(float4(q.y, 100.0 - q.x, 100.0 - q.y, q.x));
                float m = d.x, ek = e.x, st = starts.x, along = q.x, outw = -q.y;
                if (d.y < m) { m = d.y; ek = e.y; st = starts.y; along = q.y; outw = q.x - 100.0; }
                if (d.z < m) { m = d.z; ek = e.z; st = starts.z; along = q.x; outw = q.y - 100.0; }
                if (d.w < m) { m = d.w; ek = e.w; st = starts.w; along = q.y; outw = -q.x; }
                if (st < -0.5)
                {
                    /* PM_114: a side of the board's rim, drawn by one of two pens from the top's middle round to the
                       bottom's (_RvRim cells along each): -(1 + 1000 mode + 2 k0), k0 where its pen reaches it (cells),
                       mode 0 along it, 1 against, 2 from its middle out (the top's middle cell), 3 from its ends in
                       (the bottom's) */
                    float code = floor(-st - 1.0 + 0.5), mode = floor(code / 1000.0), k0 = (code - mode * 1000.0) * 0.5;
                    float a = clamp(along, 0.0, 100.0) / 100.0;
                    float sr = mode < 0.5 ? a : mode < 1.5 ? 1.0 - a : mode < 2.5 ? abs(a - 0.5) : 0.5 - abs(a - 0.5);
                    return saturate((_RvRim - k0 - sr) / 0.015 + 0.5);
                }
                float f = saturate((_RvTime - st) / max(_RvEdgeSec, 1e-3));
                f = f * f * (3.0 - 2.0 * f);
                if (f <= 0.0) return 0.0;
                if (f >= 1.0) return 1.0;
                along = clamp(along, 0.0, 100.0);
                float s;
                if (abs(ek) > 0.5)
                {
                    float b = outw * (ek > 0.5 ? 1.0 : -1.0);          // towards the bulge
                    float2 r = float2(along - 50.0, b - OFF);
                    float arcLen = ARCANG * R, total = 2.0 * (50.0 - HALF) + arcLen;
                    float dArc = abs(length(r) - R), dLine = abs(b);
                    if (abs(along - 50.0) < HALF || (b > -2.0 && dArc < dLine && abs(along - 50.0) < R + 6.0))
                    {
                        float prog = clamp(fmod(A0 - atan2(r.y, r.x) + 4.0 * PI, 2.0 * PI), 0.0, ARCANG);
                        s = ((50.0 - HALF) + prog * R) / total;
                    }
                    else s = (along < 50.0 ? along : along - 2.0 * HALF + arcLen) / total;
                }
                else s = along / 100.0;
                return saturate((f - s) / 0.015 + 0.5);
            }

            // Shape scaled by s about the cell centre, as an SVG scale() would.
            float sdScaled(float2 p, float4 e, float s) { return sdPiece((p - 50.0) / s + 50.0, e) * s; }

            float3 shade(float3 c, float amt) { return amt > 0 ? c + (1.0 - c) * amt : c * (1.0 + amt); }

            float4 over(float4 top, float4 bottom) { return top + bottom * (1.0 - top.a); }   // premultiplied

            /* Codex kit (Assets/Art/Pieces/Kit81): tile of piece_TOP-RIGHT-BOTTOM-LEFT in a 9x9 atlas,
               index = a(U)*27 + a(R)*9 + a(D)*3 + a(L) with O(tab)=0, F=1, I(notch)=2, row 0 at the top.
               Tile: 640 px canvas, the 384 px cell centred = cell units -33.3..133.3. */
            float2 kitUV(float2 q, float4 e)
            {
                float4 a = e > 0.5 ? 0.0 : (e < -0.5 ? 2.0 : 1.0);
                float idx = a.x * 27.0 + a.y * 9.0 + a.z * 3.0 + a.w;
                float2 t = saturate((q + 33.3333) / 166.6667);
                float col = fmod(idx, 9.0), row = floor(idx / 9.0);
                return (float2(col, 8.0 - row) + float2(t.x, 1.0 - t.y) * 0.996 + 0.002) / 9.0;
            }

            // 1 inside the kit tile, 0 outside (the quad's pad is wider than the tile: no edge-pixel smear)
            float kitIn(float2 q)
            {
                float2 t = (q + 33.3333) / 166.6667;
                return step(0.0, t.x) * step(t.x, 1.0) * step(0.0, t.y) * step(t.y, 1.0);
            }

            float4 frag(V i) : SV_Target
            {
                float2 p = i.p;
                float aa = max(length(fwidth(p)) * 0.75, 1e-3);
                float lift = saturate(_Lift);

                // lifted pieces grow 5% around their centre (web .pc.lift ... scale(1.05))
                float2 q = (p - 50.0) / (1.0 + 0.05 * lift) + 50.0;

                float dWhite = sdScaled(q, i.edges, 1.088);
                float dDark  = sdScaled(q, i.edges, 1.032);
                float dFill  = sdPiece(q, i.edges);

                float3 baseC = i.color.rgb;
                // PM_86 dive: the pieces start as the plain picture (look 0) with the cuts drawn in by RvSeam, and take
                // their own look (contrast, gradient, bevel, kit overlay, shadow, pinned grey) after the cuts are done
                float look = _RvOn > 0.5 ? saturate(_RvLook) : 1.0;
                float pinned = saturate(_Gray) * look;
                float lum = dot(baseC, float3(0.299, 0.587, 0.114));
                baseC = lerp(baseC, lum.xxx, 0.55 * pinned) * lerp(1.0, 0.82, pinned);

                // fill: gradient over the -32..132 box of the SVG
                float t = saturate((q.y + 32.0) / 164.0);
                float3 fill = lerp(shade(baseC, 0.44), shade(baseC, -0.22), t);
                // highlight: radialGradient cx 30% cy 18% r 56%, white .46 -> .05 at .55 -> 0
                float hr = length(q - float2(-32.0 + 0.30 * 164.0, -32.0 + 0.18 * 164.0)) / (0.56 * 164.0);
                float hA = hr < 0.55 ? lerp(0.46, 0.05, hr / 0.55) : lerp(0.05, 0.0, saturate((hr - 0.55) / 0.45));
                fill = fill + (1.0 - fill) * hA;
                float3 darkC = shade(baseC, -0.5);

                // level image: this point's place on the whole board (y up in the texture)
                float imageAmt = saturate(_ImageMix);
                float3 rawImg = fill;
                if (imageAmt > 0.001)
                {
                    float2 bp = (i.cell * 100.0 + p) / (max(_BoardCells.xy, 1.0) * 100.0);
                    float2 bq = saturate(float2(bp.x, 1.0 - bp.y));
                    float2 iuv = bq * _Image_ST.xy + _Image_ST.zw;   // PM_89: the picture's crop at the board's proportions (LevelImages.Crop)
                    if (_ImageWarp > 0.5)
                    {
                        // PM_90 §3: over the dive's pull back the picture eases from the way it arrived to the board's crop
                        float3 hq = float3(bq, 1.0);
                        float hz = dot(_ImageH2.xyz, hq);
                        iuv = saturate(float2(dot(_ImageH0.xyz, hq), dot(_ImageH1.xyz, hq)) / (abs(hz) > 1e-6 ? hz : 1e-6));
                    }
                    float3 img = SAMPLE_TEXTURE2D(_Image, sampler_Image, iuv).rgb;
                    rawImg = img;
                    float il = dot(img, float3(0.299, 0.587, 0.114));
                    img = lerp(img, float3(il, il, il), 0.55 * pinned) * lerp(1.0, 0.82, pinned);
                    float3 imgFill = img;                                             // PM_116 &renk=canli: the picture's own
                    if (_PieceVivid < 0.5)
                    {
                        img = lerp(img, float3(0.5, 0.5, 0.5), 0.12);                               // ease contrast so the cut reads
                        imgFill = lerp(shade(img, 0.12), shade(img, -0.10), t);       // the gradient, softer
                        imgFill = imgFill + (1.0 - imgFill) * hA * 0.55;              // the highlight, softer
                    }
                    fill = lerp(fill, imgFill, imageAmt);
                    darkC = lerp(darkC, shade(img, -0.55), imageAmt);
                }
                // Codex skin body (skin.json "body"): the tileable texture, one tile per cell, under the picture
                float3 skinTex = SAMPLE_TEXTURE2D(_SkinTex, sampler_SkinTex, i.p).rgb;
                fill = lerp(fill, fill * skinTex * 1.12, _SkinMix);
                fill = fill + (1.0 - fill) * saturate(_Flash) * 0.9;
                if (_RvOn > 0.5 && imageAmt > 0.001) fill = lerp(rawImg, fill, look);

                float cWhite = saturate(0.5 - dWhite / aa);
                float cDark  = saturate(0.5 - dDark / aa);
                float cFill  = saturate(0.5 - dFill / aa);

                float4 col; float shA, gA;
                float offY = lerp(2.0, 12.0, lift) * _PtToUnit, blur = lerp(4.0, 18.0, lift) * _PtToUnit, gR = 9.0 * _PtToUnit;
                if (_KitOn > 0.5)
                {
                    float2 kuv = kitUV(q, i.edges);
                    float kin = kitIn(q);
                    float m = SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kuv).a * kin;
                    /* PM_115: in the dive's plain picture (look 0, the cuts drawn in) the samples the picture does not
                       show are skipped: the kit's overlay, the bevel and the shadow (all times look), and the rim's
                       ring where its cut is not drawn yet (times seam). Each skipped term is exactly 0 there, so the
                       picture is the same to the bit; the game itself (_RvOn 0) runs as before. */
                    bool plain = _RvOn > 0.5 && _RvFast > 0.5 && look <= 0.0;
                    float4 ov = plain ? float4(0, 0, 0, 0) : SAMPLE_TEXTURE2D(_KitOver, sampler_KitOver, kuv) * kin;
                    if (imageAmt > 0.001)
                    {
                        // painted board (painting=1): the cut must read inside a busy picture (Zeyd 2026-10-26)
                        float thick = _RSEdge > 0.5 ? 1.5 : 1.0;
                        float r = 1.1 * thick * _PtToUnit;                            // ~3 device px (thick: ~4-5 px)
                        float mOut = 0.0, mIn = 1.0, mOut2 = 0.0;
                        float seam = _RvOn > 0.5 ? RvSeam(q, i.edges, i.starts) : 1.0;   // PM_86: the cut drawn in by the pen
                        bool ring = !(_RvOn > 0.5 && _RvFast > 0.5) || seam > 0.0;
                        if (ring)
                        for (int k = 0; k < 8; k++)
                        {
                            float an = k * 0.785398;
                            float2 o = float2(cos(an), sin(an)) * r;
                            float mo = SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + o, i.edges)).a * kitIn(q + o);
                            mOut = max(mOut, mo);
                            float2 o3 = o * 1.9;                                      // soft dark halo just outside the rim
                            mOut2 = max(mOut2, SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + o3, i.edges)).a * kitIn(q + o3));
                            float2 o2 = o * 1.8;
                            mIn = min(mIn, SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + o2, i.edges)).a * kitIn(q + o2));
                        }
                        float2 d = float2(r, r) * 1.6;                                // bevel: light top-left, dark bottom-right
                        float bev = plain ? 0.0 : SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + d, i.edges)).a * kitIn(q + d)
                                  - SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q - d, i.edges)).a * kitIn(q - d);
                        float3 pf = fill + bev * 0.16 * look;
                        float band = saturate(m - mIn) * seam;                        // ~2 px just inside the edge
                        pf = lerp(pf, float3(0.973, 0.922, 0.816), band * (_RSEdge > 0.5 ? 0.8 : 0.6));   // cream #F8EBD0, 60 % (80 % thick)
                        col = over(float4(ov.rgb * ov.a, ov.a) * m * 0.6 * look, float4(pf, 1) * m);
                        float outline = saturate(mOut - m) * seam;                    // navy #0B2A36 rim outside the shape
                        float3 rim = _RSEdge > 1.5 ? float3(0, 0, 0) : _RSEdge > 0.5 ? float3(0.024, 0.086, 0.114) : float3(0.043, 0.165, 0.212);
                        col = over(col, float4(rim, 1) * outline);                     // black / #06161D / #0B2A36
                        if (_RSEdge > 0.5) col = over(col, float4(0, 0, 0, 1) * saturate(mOut2 - mOut) * 0.35 * seam);
                    }
                    else
                    {
                        float4 fl = SAMPLE_TEXTURE2D(_KitFlat, sampler_KitFlat, kuv) * kin;
                        float fl_l = dot(fl.rgb, float3(0.299, 0.587, 0.114));
                        fl.rgb = lerp(fl.rgb, fl_l.xxx, 0.55 * pinned) * lerp(1.0, 0.82, pinned);
                        fl.rgb = fl.rgb + (1.0 - fl.rgb) * saturate(_Flash) * 0.9;
                        col = float4(fl.rgb * fl.a, fl.a);
                    }
                    float ms = plain && imageAmt > 0.001 ? 0.0 : SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q - float2(0, offY), i.edges)).a * kitIn(q - float2(0, offY));
                    shA = lerp(0.42, 0.55, lift) * ms;
                    if (plain && imageAmt > 0.001) shA = 0.0;                         // PM_115: times look, below
                    else if (imageAmt > 0.001)
                    {
                        float2 so = float2(4.0, 4.0) * _PtToUnit, sb = float2(1.5, 0) * _PtToUnit;
                        float s4 = 0.0;
                        for (int j = 0; j < 4; j++)
                        {
                            float2 sq = q - so + (j == 0 ? sb : j == 1 ? -sb : j == 2 ? sb.yx : -sb.yx);
                            s4 += SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(sq, i.edges)).a * kitIn(sq);
                        }
                        shA = max(0.42 * ms * (1.0 - lift), 0.35 * lift * s4 * 0.25);   // resting: the old soft drop; dragged: down-right
                        shA *= look;                                                  // PM_86: the parting shadow comes after the cuts
                    }
                    // highlight (blocker coral / popped amber) on the piece itself: an outer glow lit the notches and the
                    // cell box around them (the red "7" next to a dragged piece, PM_MESAJ_16)
                    gA = 0;
                    col.rgb = lerp(col.rgb, _GlowColor.rgb * col.a, saturate(_Glow) * 0.45);
                    // PM_127 §2.1: a lesson's lit piece: a soft gold halo 2-3 pt outside its own shape (the kit mask), behind it
                    if (_Halo > 0.001)
                    {
                        float h1 = 0.0, h2 = 0.0;
                        for (int k3 = 0; k3 < 8; k3++)
                        {
                            float an3 = k3 * 0.785398 + 0.3927;
                            float2 o3 = float2(cos(an3), sin(an3)) * (1.4 * _PtToUnit);
                            h1 = max(h1, SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + o3, i.edges)).a * kitIn(q + o3));
                            h2 = max(h2, SAMPLE_TEXTURE2D(_KitMask, sampler_KitMask, kitUV(q + o3 * 2.2, i.edges)).a * kitIn(q + o3 * 2.2));
                        }
                        float haloA = saturate(_Halo) * saturate(max(h1, h2 * 0.55) - m);
                        col = over(col, float4(1.0, 0.80, 0.30, 1) * haloA);
                    }
                }
                else
                {
                    col = float4(_Rim.rgb, 1) * (_Rim.a * cWhite);   // white rim; Codex skin: dark outline
                    col = over(float4(darkC, 1) * cDark, col);
                    col = over(float4(fill, 1) * cFill, col);

                    // drop shadow: 0 2px 4px .42 at rest, 0 12px 18px .55 when lifted (CSS px = points)
                    offY = lerp(2.0, 12.0, lift) * _PtToUnit;
                    blur = lerp(4.0, 18.0, lift) * _PtToUnit;
                    float dSh = sdScaled(q - float2(0, offY), i.edges, 1.088);
                    shA = lerp(0.42, 0.55, lift) * (1.0 - smoothstep(-blur * 0.5, blur, dSh));

                    // glow (blocker coral, popped amber): drop-shadow(0 0 7px colour)
                    gR = 9.0 * _PtToUnit;
                    gA = saturate(_Glow) * (1.0 - smoothstep(0.0, gR, dWhite)) * (1.0 - cWhite * 0.6);
                }
                float4 under = over(float4(_GlowColor.rgb, 1) * gA, float4(0, 0, 0, 1) * shA);
                col = over(col, under);

                col *= saturate(_Alpha);
                col.rgb = ToOutput(col.rgb / max(col.a, 1e-4)) * col.a;   // colours are authored in sRGB
                return col;
            }
            ENDHLSL
        }
    }
}
