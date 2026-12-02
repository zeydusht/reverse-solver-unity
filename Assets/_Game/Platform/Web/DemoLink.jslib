// GOREV_DEMO: the demo's LinkedIn button. The game sees the tap a frame after the press, outside the browser's
// gesture, where Safari blocks a new tab; so the tab opens on the finger's release (inside the gesture), or after
// 1 s if no release comes. A blocked tab falls back to the same tab.
mergeInto(LibraryManager.library, {
  RsDemoOpenOnRelease: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var done = false;
    function open() {
      if (done) return;
      done = true;
      document.removeEventListener('pointerup', open, true);
      document.removeEventListener('touchend', open, true);
      var w = null;
      try { w = window.open(url, '_blank'); } catch (e) {}
      if (w) { try { w.opener = null; } catch (e) {} } else location.href = url;
    }
    document.addEventListener('pointerup', open, true);
    document.addEventListener('touchend', open, true);
    setTimeout(open, 1000);
  }
});
