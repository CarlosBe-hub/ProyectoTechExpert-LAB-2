(() => {
    const esc = (str) => String(str ?? '')
        .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;').replace(/'/g, '&#39;');

    window.BuscadorAjax = {
        esc,
        init(cfg) {
            const input = typeof cfg.input === 'string' ? document.querySelector(cfg.input) : cfg.input;
            const hidden = typeof cfg.hidden === 'string' ? document.querySelector(cfg.hidden) : cfg.hidden;
            const dropdown = typeof cfg.dropdown === 'string' ? document.querySelector(cfg.dropdown) : cfg.dropdown;
            const chip = typeof cfg.chip === 'string' ? document.querySelector(cfg.chip) : cfg.chip;
            if (!input || !hidden || !dropdown || !chip) return null;

            const emptyValue = cfg.emptyValue ?? '';
            const sinResultados = cfg.sinResultados ?? 'No se encontraron coincidencias.';
            let timer = null;
            let reqSeq = 0;

            function cerrar() {
                dropdown.classList.remove('show');
                dropdown.innerHTML = '';
            }

            function mostrarSeleccion(texto) {
                chip.innerHTML = `
                    <span class="badge bg-light text-dark border d-inline-flex align-items-center gap-2 py-2 px-3 fw-normal fs-6 w-100 justify-content-between">
                        <span class="text-truncate">${esc(texto)}</span>
                        <button type="button" class="btn-close btn-sm" aria-label="Quitar selección" data-quitar></button>
                    </span>`;
                chip.classList.remove('d-none');
                input.classList.add('d-none');
                cerrar();
            }

            function limpiar(notificar = true) {
                hidden.value = emptyValue;
                chip.innerHTML = '';
                chip.classList.add('d-none');
                input.value = '';
                input.classList.remove('d-none');
                cerrar();
                if (notificar && typeof cfg.onClear === 'function') cfg.onClear();
            }

            async function buscar(pagina = 1) {
                const seq = ++reqSeq;
                const params = new URLSearchParams({ q: input.value.trim(), pagina });
                let resp;
                try {
                    resp = await fetch(`${cfg.url}?${params}`);
                } catch {
                    return;
                }
                if (!resp.ok || seq !== reqSeq) return;
                const data = await resp.json();
                if (seq !== reqSeq) return;

                let html = '';
                if (!data.items || data.items.length === 0) {
                    html = `<div class="px-3 py-2 text-muted small">${esc(sinResultados)}</div>`;
                } else {
                    html = data.items.map((item, idx) =>
                        `<button type="button" class="dropdown-item py-2 border-bottom text-start" data-idx="${idx}">${cfg.renderItem(item, esc)}</button>`
                    ).join('');
                }

                if (data.totalPaginas > 1) {
                    html += `
                        <div class="d-flex justify-content-between align-items-center px-2 py-1 bg-light small">
                            <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none" data-pag="${data.paginaActual - 1}" ${data.paginaActual <= 1 ? 'disabled' : ''}>← Anterior</button>
                            <span class="text-muted">Pág. ${data.paginaActual} / ${data.totalPaginas}</span>
                            <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none" data-pag="${data.paginaActual + 1}" ${data.paginaActual >= data.totalPaginas ? 'disabled' : ''}>Siguiente →</button>
                        </div>`;
                }

                dropdown.innerHTML = html;
                dropdown._items = data.items || [];
                dropdown.classList.add('show');
            }

            input.addEventListener('click', (e) => e.stopPropagation());
            input.addEventListener('focus', () => {
                if (!dropdown.classList.contains('show')) buscar(1);
            });
            input.addEventListener('input', () => {
                clearTimeout(timer);
                timer = setTimeout(() => buscar(1), 250);
            });

            dropdown.addEventListener('click', (e) => {
                e.stopPropagation();
                const btnPag = e.target.closest('button[data-pag]');
                if (btnPag && !btnPag.disabled) {
                    buscar(Number(btnPag.dataset.pag));
                    return;
                }
                const btnItem = e.target.closest('button[data-idx]');
                if (!btnItem) return;
                const item = dropdown._items?.[Number(btnItem.dataset.idx)];
                if (!item) return;

                hidden.value = cfg.getId(item);
                mostrarSeleccion(cfg.getTexto(item));
                if (typeof cfg.onSelect === 'function') cfg.onSelect(item);
            });

            chip.addEventListener('click', (e) => {
                if (e.target.closest('[data-quitar]')) {
                    limpiar(true);
                    input.focus();
                }
            });

            document.addEventListener('click', (e) => {
                if (!input.contains(e.target) && !dropdown.contains(e.target)) {
                    cerrar();
                }
            });

            if (cfg.valorInicial && cfg.valorInicial.id && Number(cfg.valorInicial.id) > 0 && cfg.valorInicial.texto) {
                hidden.value = cfg.valorInicial.id;
                mostrarSeleccion(cfg.valorInicial.texto);
            }

            return { limpiar, buscar, mostrarSeleccion, cerrar };
        }
    };
})();