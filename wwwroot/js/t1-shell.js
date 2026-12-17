/* T1 Agent Console shell for the MVC layout (_LayoutT1.cshtml). 261208.r23 (r23: the date and time under the page title follow the page language (the <html lang> written by the layout), 24-hour clock. r22: the greeting and the menu button labels come from data-* attributes written by the layout with SharedLocalizer; English is only the fallback. r7: the date and time under the page title fills in on every page)
 * Made from the t1.js of the T1 dashboard, with these changes:
 *  - the menu links are read from the server-rendered <a> elements (no data-fly strings, no innerHTML);
 *  - the active link/group is set by the server (_SideBarT1.cshtml), not guessed from "page.html";
 *  - the language menu posts the real form (culture -> Home/SetLanguage), no localStorage language;
 *  - ALL events are delegated on document and nothing keeps element references: the Vue root (#app) of the layout
 *    can be re-rendered by Vue and the shell keeps working;
 *  - init runs on window "load" (after Vue has mounted).
 */
(function () {
  'use strict';

  var $ = function (s, r) { return (r || document).querySelector(s); };
  var $$ = function (s, r) { return Array.prototype.slice.call((r || document).querySelectorAll(s)); };
  var fmt = function (n, d, sep) {
    var s = Number(n).toFixed(d || 0);
    if (sep) { var p = s.split('.'); p[0] = p[0].replace(/\B(?=(\d{3})+(?!\d))/g, ','); s = p.join('.'); }
    return s;
  };
  var mq = window.matchMedia('(max-width:760px)');
  var NAV_KEY = 't1-nav';

  /* ---- toast (#toast) ---- */
  var toastTimer;
  function say(msg, icon) {
    var t = $('#toast');
    if (!t) return;
    t.textContent = '';
    if (icon) { var i = document.createElement('i'); i.className = 'ph ph-' + icon; t.appendChild(i); }
    t.appendChild(document.createTextNode(msg));
    t.classList.add('on');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(function () { t.classList.remove('on'); }, 2000);
  }

  /* ---- copy ---- */
  function copy(text, btn) {
    var done = function () {
      if (!btn) return;
      btn.classList.add('done');
      setTimeout(function () { btn.classList.remove('done'); }, 1700);
    };
    try { navigator.clipboard.writeText(text).then(done, done); } catch (e) { done(); }
  }

  /* ---- navigation ---- */
  function subOf(btn) {
    var n = btn.nextElementSibling;
    return n && n.classList.contains('r-sub') ? n : null;
  }
  function closeFly() {
    var fly = $('#fly'), scrim = $('#scrim');
    if (fly) fly.classList.remove('show');
    if (scrim) scrim.classList.remove('show');
    $$('.r-btn').forEach(function (b) { b.classList.remove('open'); });
  }
  function closeSubs() {
    $$('.r-sub').forEach(function (s) { s.classList.remove('open'); });
    $$('.r-btn').forEach(function (b) { b.classList.remove('x-open'); });
  }
  function openHere() {                                  // open the group that holds the active link
    $$('.r-btn[data-fly]').forEach(function (b) {
      var s = subOf(b);
      if (s && s.querySelector('a.active')) { s.classList.add('open'); b.classList.add('x-open'); }
    });
  }
  function setMobile(open) {
    document.body.classList.toggle('nav-m', open);
    var burger = $('#burger');
    if (burger) burger.setAttribute('aria-expanded', open);
    if (open) { closeFly(); openHere(); }
  }
  function setNav(x, save) {
    document.body.classList.toggle('nav-x', x);
    var tog = $('#navTog');
    if (tog) {
      var t = x ? (tog.getAttribute('data-collapse') || 'Collapse menu') : (tog.getAttribute('data-expand') || 'Expand menu');
      tog.setAttribute('aria-expanded', x);
      tog.setAttribute('aria-label', t);
      var tip = tog.querySelector('.tip');
      if (tip) tip.textContent = t;
    }
    closeFly();
    if (!x) closeSubs(); else openHere();
    if (save) { try { localStorage.setItem(NAV_KEY, x ? 'x' : 'c'); } catch (e) {} }
  }
  /* phones: the drawer always uses the expanded layout; leaving phone width restores the saved state */
  function syncMobile() {
    if (mq.matches) {
      document.body.classList.add('nav-x');
      openHere();
    } else {
      setMobile(false);
      var c = false;
      try { c = localStorage.getItem(NAV_KEY) === 'c'; } catch (e) {}
      setNav(!c, false);
    }
  }

  /* a click on a group button: expanded rail / phone = open the sub menu inline; collapsed rail = the fly-out panel */
  function onGroup(b) {
    var sub = subOf(b);
    if (document.body.classList.contains('nav-x') || mq.matches) {
      if (!sub) return;
      var o = !sub.classList.contains('open');
      closeSubs();
      sub.classList.toggle('open', o);
      b.classList.toggle('x-open', o);
      return;
    }
    if (b.classList.contains('open')) { closeFly(); return; }

    var fly = $('#fly'), scrim = $('#scrim'), title = $('#flyTitle'), box = $('#flyLinks');
    if (!fly || !title || !box) return;
    title.textContent = b.getAttribute('data-fly') || '';
    box.textContent = '';
    if (sub) {
      $$('a', sub).forEach(function (src) {              // new elements: ids are not copied, text is not read as HTML
        var a = document.createElement('a');
        a.href = src.getAttribute('href') || '#';
        if (src.getAttribute('target')) { a.target = src.getAttribute('target'); a.rel = 'noopener'; }
        if (src.classList.contains('active')) { a.className = 'active'; a.setAttribute('aria-current', 'page'); }
        a.appendChild(document.createTextNode(src.textContent.trim()));
        var arrow = document.createElement('i');
        arrow.className = 'ph ph-arrow-right';
        a.appendChild(arrow);
        box.appendChild(a);
      });
    }
    $$('.r-btn').forEach(function (x) { x.classList.toggle('open', x === b); });
    fly.classList.remove('show');
    void fly.offsetWidth;
    fly.classList.add('show');
    if (scrim) scrim.classList.add('show');
  }

  /* ---- language: the hidden select + form of _LanguageT1Partial are the real ones ---- */
  function closeLang() {
    var lm = $('#langMenu'), lb = $('#langBtn');
    if (lm) lm.classList.remove('show');
    if (lb) lb.setAttribute('aria-expanded', 'false');
  }
  function chooseCulture(value) {
    var sel = $('#requestCulture_RequestCulture_UICulture_Name'), form = $('#selectLanguage');
    if (!sel || !form || !value) return;
    var known = Array.prototype.some.call(sel.options, function (o) { return o.value === value; });
    if (!known) return;                                  // only a culture that the server listed
    sel.value = value;
    form.submit();
  }

  /* ---- drawer ---- */
  function openDrawer(id) {
    var d = document.getElementById(id);
    if (!d) return;
    var sc = $('.dscrim');
    if (!sc) { sc = document.createElement('div'); sc.className = 'dscrim'; document.body.appendChild(sc); }
    d.classList.add('show');
    sc.classList.add('show');
    var f = d.querySelector('input,button');
    if (f) setTimeout(function () { f.focus(); }, 300);
  }
  function closeDrawer() {
    $$('.drawer.show').forEach(function (d) { d.classList.remove('show'); });
    var sc = $('.dscrim');
    if (sc) sc.classList.remove('show');
  }

  /* ---- count-up for [data-count] ---- */
  function countUp(root) {
    $$('[data-count]', root).forEach(function (el) {
      var to = parseFloat(el.getAttribute('data-count')), d = +(el.getAttribute('data-dec') || 0), sep = el.hasAttribute('data-sep'), pre = el.getAttribute('data-pre') || '';
      if (!to || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
      var t0 = null;
      function step(t) {
        if (!t0) t0 = t;
        var k = Math.min(1, (t - t0) / 900), e = 1 - Math.pow(1 - k, 3);
        el.textContent = pre + fmt(to * e, d, sep);
        if (k < 1) requestAnimationFrame(step);
      }
      requestAnimationFrame(step);
    });
  }

  /* ---- ONE click handler for everything (delegated) ---- */
  document.addEventListener('click', function (e) {
    var t = e.target;
    if (!t || !t.closest) return;
    var x;

    if (t.closest('#navTog')) { setNav(!document.body.classList.contains('nav-x'), true); return; }
    if (t.closest('#burger')) { setMobile(!document.body.classList.contains('nav-m')); return; }
    if (t.closest('#navClose')) { setMobile(false); return; }
    if (t.closest('#scrim')) { closeFly(); setMobile(false); return; }
    if ((x = t.closest('.r-btn[data-fly]'))) { onGroup(x); return; }
    if (t.closest('.rail a') && mq.matches) setMobile(false);      // a link of the drawer: close the drawer, the link still works

    if ((x = t.closest('#langBtn'))) {
      var lm = $('#langMenu');
      if (lm) { var on = lm.classList.toggle('show'); x.setAttribute('aria-expanded', on); }
      return;
    }
    if ((x = t.closest('#langMenu button[data-culture]'))) { chooseCulture(x.getAttribute('data-culture')); return; }
    if (!t.closest('.lang')) closeLang();

    if ((x = t.closest('.seg[data-single] button'))) {               // segmented control
      var seg = x.closest('.seg');
      $$('button', seg).forEach(function (b) { b.classList.toggle('on', b === x); b.setAttribute('aria-pressed', b === x); });
      seg.dispatchEvent(new CustomEvent('change', { detail: x.getAttribute('data-v') || x.textContent.trim() }));
      return;
    }
    if ((x = t.closest('[data-disclose]'))) {                        // disclosure
      var target = document.getElementById(x.getAttribute('data-disclose'));
      if (target) { var o = target.classList.toggle('open'); x.setAttribute('aria-expanded', o); x.classList.toggle('x-open', o); }
      return;
    }
    if ((x = t.closest('[data-drawer]'))) { e.preventDefault(); openDrawer(x.getAttribute('data-drawer')); return; }
    if (t.closest('[data-close]') || t.closest('.dscrim')) closeDrawer();
  });

  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') { closeFly(); closeLang(); setMobile(false); closeDrawer(); }
  });

  /* phones: a hairline appears under the sticky top bar once the page scrolls */
  window.addEventListener('scroll', function () {
    var tb = $('#topbar');
    if (tb) tb.classList.toggle('stuck', window.scrollY > 4);
  }, { passive: true });

  if (mq.addEventListener) mq.addEventListener('change', syncMobile);
  else if (mq.addListener) mq.addListener(syncMobile);

  /* ---- start (after the page, and so after Vue, is ready) ---- */
  function init() {
    syncMobile();
    var g = $('#greet');                                             // the greeting of the dashboard
    if (g && g.getAttribute('data-greet') === '1') {
      var h = new Date().getHours(), n = g.getAttribute('data-name') || '';
      var hello = h < 12 ? (g.getAttribute('data-morning') || 'Good morning')
                : h < 18 ? (g.getAttribute('data-afternoon') || 'Good afternoon')
                : (g.getAttribute('data-evening') || 'Good evening');
      g.textContent = hello + (n ? ', ' + n : '');
    }
    countUp(document);
    var ck = $('#clock');                                            // the date and time under the page title
    if (ck) {
      // the language comes from <html lang> (the layout writes the page culture). English keeps the en-GB order ("Tuesday 8 December at 15:55").
      var pageLang = (document.documentElement.getAttribute('lang') || 'en').trim();
      var clockLocale = /^en/i.test(pageLang) ? 'en-GB' : pageLang;
      var clockOpts = { weekday: 'long', day: 'numeric', month: 'long', hour: '2-digit', minute: '2-digit', hourCycle: 'h23', timeZone: 'Asia/Kuala_Lumpur' };
      var tickClock = function () {
        var now = new Date();
        try {
          ck.textContent = new Intl.DateTimeFormat(clockLocale, clockOpts).format(now);
        } catch (e) {
          try { ck.textContent = new Intl.DateTimeFormat('en-GB', clockOpts).format(now); } catch (e2) { }
        }
      };
      tickClock();
      setInterval(tickClock, 30000);
    }
    var tb = $('#topbar');
    if (tb) tb.classList.toggle('stuck', window.scrollY > 4);
    requestAnimationFrame(function () { requestAnimationFrame(function () { document.body.classList.remove('preload'); }); });
  }
  if (document.readyState === 'complete') init(); else window.addEventListener('load', init);

  window.T1 = { $: $, $$: $$, fmt: fmt, say: say, copy: copy, countUp: countUp, openDrawer: openDrawer, closeDrawer: closeDrawer };
})();