"use strict";
// Tablas paginadas en el servidor: columna fija, columnas que se eligen y se recuerdan, pantalla completa y fichas en teléfono.
(() => {
  const template = document.getElementById("lista-herramientas");
  if (!template) { return; }
  const saved = {
    read: key => { try { const value = JSON.parse(localStorage.getItem(key)); return Array.isArray(value) ? value : []; } catch { return []; } },
    write: (key, value) => { try { localStorage.setItem(key, JSON.stringify(value)); } catch { /* Sin almacenamiento, la elección dura esta página. */ } }
  };
  // El marco termina con la pantalla, para que su barra horizontal quede a la vista.
  const fitFrame = frame => {
    const top = frame.getBoundingClientRect().top + (frame.closest(".lista-ampliada") ? 0 : window.scrollY);
    frame.style.setProperty("--mod-arriba", top < window.innerHeight * .6 ? `${Math.round(top)}px` : "11rem");
  };
  const fitFrames = () => document.querySelectorAll(".tabla-marco").forEach(fitFrame);

  const enhance = frame => {
    const table = frame.querySelector("table");
    const headers = [...table.tHead.rows[0].cells];
    const rows = [...table.tBodies[0].rows].filter(row => row.cells.length === headers.length);
    if (!rows.length) { return; }
    const lines = [table.tHead.rows[0], ...rows];
    const titles = headers.map(header => header.textContent.trim());
    rows.forEach(row => titles.forEach((title, column) => { row.cells[column].dataset.columna = title; }));
    // Como ficha, el navegador deja de anunciarla como tabla: los roles conservan renglones y columnas.
    table.classList.add("tabla-fichas");
    table.setAttribute("role", "table");
    [table.tHead, table.tBodies[0]].forEach(section => section.setAttribute("role", "rowgroup"));
    lines.forEach(row => {
      row.setAttribute("role", "row");
      [...row.cells].forEach(cell => cell.setAttribute("role", cell.tagName === "TH" ? "columnheader" : "cell"));
    });

    const tools = template.content.firstElementChild.cloneNode(true);
    const list = document.createElement("div");
    const pager = frame.nextElementSibling?.matches(".list-pager") ? frame.nextElementSibling : null;
    frame.before(list);
    list.append(tools, frame);
    if (pager) { list.append(pager); }

    const menu = tools.querySelector(".lista-columnas");
    const summary = menu.querySelector("summary");
    const label = summary.querySelector("span");
    const options = tools.querySelector(".lista-opciones");
    const choices = headers.map((_, column) => column).filter(column => !/^acciones$/i.test(titles[column]));
    // Los títulos van en la clave: dos tablas de la misma dirección no comparten la elección.
    const key = `medicapp-columnas:${location.pathname.replace(/\/\d+$/, "")}:${titles.join("|")}`;
    let hidden = saved.read(key).filter(column => choices.includes(column));
    if (hidden.length >= choices.length) { hidden = []; }
    const show = () => {
      const first = choices.find(column => !hidden.includes(column));
      lines.forEach(row => choices.forEach(column => {
        row.cells[column].hidden = hidden.includes(column);
        row.cells[column].classList.toggle("tabla-fija", column === first);
      }));
      const { texto, una, varias } = label.dataset;
      label.textContent = hidden.length ? `${texto} (${hidden.length} ${hidden.length === 1 ? una : varias})` : texto;
    };
    choices.forEach(column => {
      const option = document.createElement("label");
      const check = document.createElement("input");
      check.type = "checkbox";
      check.checked = !hidden.includes(column);
      check.addEventListener("change", () => {
        // Siempre queda al menos una columna.
        if (!check.checked && hidden.length === choices.length - 1) { check.checked = true; return; }
        hidden = check.checked ? hidden.filter(x => x !== column) : [...hidden, column];
        show();
        saved.write(key, hidden);
      });
      option.append(check, titles[column]);
      options.append(option);
    });
    show();
    document.addEventListener("click", event => { if (!menu.contains(event.target)) { menu.open = false; } });
    menu.addEventListener("focusout", event => { if (event.relatedTarget && !menu.contains(event.relatedTarget)) { menu.open = false; } });

    const full = tools.querySelector(".lista-completa");
    const fullLabel = full.querySelector("span");
    const isFull = () => list.classList.contains("lista-ampliada");
    let covered = [];
    const setFull = open => {
      list.classList.toggle("lista-ampliada", open);
      document.body.classList.toggle("lista-ampliada-abierta", open);
      fullLabel.textContent = open ? fullLabel.dataset.salir : fullLabel.dataset.texto;
      // Lo que queda tapado no recibe el teclado; los avisos siguen disponibles.
      covered.forEach(element => { element.inert = false; });
      covered = [];
      for (let node = list; open && node !== document.body; node = node.parentElement) {
        covered.push(...[...node.parentElement.children].filter(x => x !== node && !x.inert && !x.matches("script, template, .mwz-toasts")));
      }
      covered.forEach(element => { element.inert = true; });
      fitFrame(frame);
    };
    full.addEventListener("click", () => setFull(!isFull()));
    list.addEventListener("keydown", event => {
      // Una lista desplegable abierta ya usó la tecla para cerrarse.
      if (event.key !== "Escape" || event.defaultPrevented) { return; }
      if (menu.open) { menu.open = false; summary.focus(); } else if (isFull()) { setFull(false); full.focus(); }
    });
  };

  document.querySelectorAll(".tabla-marco").forEach(enhance);
  fitFrames();
  window.addEventListener("resize", fitFrames);
})();
