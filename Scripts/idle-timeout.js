// Auto-logout after 5 minutes of inactivity. Only loaded on pages that use
// Site.Master (i.e. pages behind login) — the pre-login pages (Login,
// Register, ForgotPassword) don't need an idle timer since there's no
// session to lose.
(function () {
    var IDLE_LIMIT_MS = 5 * 60 * 1000; // 5 minutes, matches Web.config sessionState timeout
    var idleTimer = null;

    function goToTimeoutPage() {
        window.location.href = "/Login.aspx?timeout=1";
    }

    function resetTimer() {
        if (idleTimer) clearTimeout(idleTimer);
        idleTimer = setTimeout(goToTimeoutPage, IDLE_LIMIT_MS);
    }

    ["mousemove", "mousedown", "keydown", "scroll", "touchstart"].forEach(function (evt) {
        document.addEventListener(evt, resetTimer, { passive: true });
    });

    resetTimer();
})();
