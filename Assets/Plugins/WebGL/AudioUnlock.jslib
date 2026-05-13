mergeInto(LibraryManager.library, {
  __ResumeWebAudio: function() {
    try {
      var AC = window.AudioContext || window.webkitAudioContext;
      if (!AC) return;
      // Unityのオーディオコンテキスト参照（バージョン差異を吸収して複数候補）
      var ctx =
        (typeof UnityAudio !== 'undefined' && UnityAudio.context) ||
        (Module && (Module['webAudioContext'] || Module['JSEvents'] && Module['JSEvents'].webAudioContext)) ||
        null;

      // 取得できない場合でも、ダミーコンテキストのresumeで解禁を促す
      if (!ctx) ctx = new AC();

      if (ctx && ctx.state === 'suspended') {
        var p = ctx.resume();
        if (p && p.then) p.then(function(){ console.log('WebAudio resumed'); });
      }
    } catch (e) {
      console.log('ResumeWebAudio failed', e);
    }
  }
});
