// Calls from C# into the page (Assets/WebGLTemplates/ReverseSolver/index.html).
mergeInto(LibraryManager.library, {
  // PM_72: Android web vibration (Haptics.cs); iPhone Safari has no navigator.vibrate, so nothing happens there.
  RS_Vibrate: function (ms) {
    try { if (navigator.vibrate) navigator.vibrate(ms); } catch (e) { }
  },


  // Load-time panel line (shown with ?debug=1).
  RS_BootReport: function (msgPtr) {
    var msg = UTF8ToString(msgPtr);
    if (typeof window.ltBoot === 'function') window.ltBoot(msg);
    else console.log('[boot] ' + msg);
  },

  RS_SetLang: function (codePtr) {
    var code = UTF8ToString(codePtr);
    try { localStorage.setItem('rs_lang', code); } catch (_) {}
    if (typeof window.rsUpdateLanguage === 'function') window.rsUpdateLanguage();
  },

  // URL query parameter; returns a heap string the caller does not free, or null.
  RS_Query: function (namePtr) {
    var name = UTF8ToString(namePtr);
    var value = new URLSearchParams(window.location.search).get(name);
    // PM_122: a folder's own defaults (magaza/: window.rsDefaults = { kaynak: 'live', c: 'qa' }); the link still wins
    if (value === null && window.rsDefaults && Object.prototype.hasOwnProperty.call(window.rsDefaults, name)) value = String(window.rsDefaults[name]);
    if (value === null) return 0;
    var size = lengthBytesUTF8(value) + 1;
    var buf = _malloc(size);
    stringToUTF8(value, buf, size);
    return buf;
  },

  // PM_142: the folder's app mode (oyna/: window.rsApp = { mode: 'oyna', surum: 'p142' }, Tools/oyna_yayin.js writes it);
  // field 'mode' or 'surum', "" when the page has none
  RS_App: function (fieldPtr) {
    var field = UTF8ToString(fieldPtr), app = window.rsApp, value = '';
    if (app && typeof app === 'object' && Object.prototype.hasOwnProperty.call(app, field)) value = String(app[field]);
    var size = lengthBytesUTF8(value) + 1, buf = _malloc(size);
    stringToUTF8(value, buf, size);
    return buf;
  },

  // PM_142: in oyna/ a value only a test tool sets before the page loads (window.rsTest, via the DevTools protocol);
  // the link is never read there. null when absent.
  RS_TestQuery: function (namePtr) {
    var name = UTF8ToString(namePtr), t = window.rsTest;
    if (!t || typeof t !== 'object' || !Object.prototype.hasOwnProperty.call(t, name)) return 0;
    var value = String(t[name]), size = lengthBytesUTF8(value) + 1, buf = _malloc(size);
    stringToUTF8(value, buf, size);
    return buf;
  },

  // PM_142: the phone's language as iOS gives it to the app: 1 Turkish, 0 anything else
  RS_DeviceTurkish: function () {
    var langs = (navigator.languages && navigator.languages.length ? navigator.languages : [navigator.language || '']);
    return /^tr\b/i.test(String(langs[0] || '')) ? 1 : 0;
  },

  // Device pixels per CSS px the canvas renders at; the template caps it at 2.
  RS_PixelRatio: function () {
    return Math.min(window.devicePixelRatio || 1, 2);
  },

  // Web name gate (index.html #nameVeil) as a real HTML input, so iOS shows
  // its own keyboard. The answer goes to Unity with SendMessage(obj, method, name).
  RS_AskName: function (objPtr, methodPtr) {
    var obj = UTF8ToString(objPtr), method = UTF8ToString(methodPtr);
    window.rsAskName(function (name) { SendMessage(obj, method, name); });
  },

  // Page hidden/shown: "hidden" on visibilitychange (hidden) and pagehide,
  // "visible" when it comes back. Sent to Unity with SendMessage.
  RS_WatchVisibility: function (objPtr, methodPtr) {
    var obj = UTF8ToString(objPtr), method = UTF8ToString(methodPtr);
    var send = function (state) { try { SendMessage(obj, method, state); } catch (e) {} };
    document.addEventListener('visibilitychange', function () { send(document.hidden ? 'hidden' : 'visible'); });
    window.addEventListener('pagehide', function () { send('hidden'); });
  },

  // Safe-area inset in CSS px: 0 left, 1 top, 2 right, 3 bottom (template --sal/--sat/--sar/--sab).
  RS_SafeInset: function (side) {
    var name = ['--sal', '--sat', '--sar', '--sab'][side];
    var probe = document.getElementById('rs-safe-probe');
    if (!probe) {
      probe = document.createElement('div');
      probe.id = 'rs-safe-probe';
      probe.style.cssText = 'position:fixed;visibility:hidden;pointer-events:none;' +
        'padding-left:var(--sal);padding-top:var(--sat);padding-right:var(--sar);padding-bottom:var(--sab)';
      document.body.appendChild(probe);
    }
    var cs = getComputedStyle(probe);
    var v = [cs.paddingLeft, cs.paddingTop, cs.paddingRight, cs.paddingBottom][side];
    return parseFloat(v) || 0;
  }
});
