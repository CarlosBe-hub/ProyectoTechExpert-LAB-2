(() => {
    const root = document.getElementById('stockApp');
    if (!root) return;

    const esAdmin = root.dataset.esAdmin === 'true';
    const tokenInput = document.querySelector('#stockToken input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';

    Vue.createApp({
        data() {
            return {
                esAdmin,
                items: [],
                categorias: [],
                cargando: false,
                guardando: false,
                filtros: {
                    q: '',
                    categoria: '',
                    estado: '',
                    soloStockBajo: false
                },
                paginacion: {
                    paginaActual: 1,
                    totalPaginas: 1,
                    totalRegistros: 0
                },
                form: {
                    idStock: 0,
                    nombre: '',
                    categoria: '',
                    cantidad: 0,
                    precioUnitario: 0,
                    descripcion: '',
                    estado: 'Disponible',
                    imagenActual: null,
                    quitarImagen: false
                },
                archivo: null,
                previewUrl: '',
                errores: {},
                errorGeneral: '',
                mensaje: { tipo: 'ok', texto: '' },
                timer: null,
                modal: null
            };
        },
        mounted() {
            this.modal = bootstrap.Modal.getOrCreateInstance(this.$refs.modalEl);
            this.cargarCategorias();
            this.cargar(1);
        },
        methods: {
            async cargarCategorias() {
                const resp = await fetch('/Stock/Categorias');
                if (resp.ok) this.categorias = await resp.json();
            },
            async cargar(pagina = 1) {
                this.cargando = true;
                try {
                    const params = new URLSearchParams({
                        q: this.filtros.q.trim(),
                        categoria: this.filtros.categoria,
                        estado: this.filtros.estado,
                        soloStockBajo: this.filtros.soloStockBajo,
                        pagina
                    });
                    const resp = await fetch(`/Stock/Listar?${params}`);
                    if (!resp.ok) return;
                    const data = await resp.json();
                    this.items = data.items || [];
                    this.paginacion = {
                        paginaActual: data.paginaActual,
                        totalPaginas: data.totalPaginas,
                        totalRegistros: data.totalRegistros
                    };
                } finally {
                    this.cargando = false;
                }
            },
            buscarConDebounce() {
                clearTimeout(this.timer);
                this.timer = setTimeout(() => this.cargar(1), 250);
            },
            limpiarForm() {
                this.form = {
                    idStock: 0,
                    nombre: '',
                    categoria: '',
                    cantidad: 0,
                    precioUnitario: 0,
                    descripcion: '',
                    estado: 'Disponible',
                    imagenActual: null,
                    quitarImagen: false
                };
                this.archivo = null;
                this.previewUrl = '';
                this.errores = {};
                this.errorGeneral = '';
                if (this.$refs.fileInput) this.$refs.fileInput.value = '';
            },
            abrirCrear() {
                this.limpiarForm();
                this.modal.show();
            },
            abrirEditar(item) {
                this.limpiarForm();
                this.form = {
                    idStock: item.idStock,
                    nombre: item.nombre,
                    categoria: item.categoria,
                    cantidad: item.cantidad,
                    precioUnitario: item.precioUnitario,
                    descripcion: item.descripcion || '',
                    estado: item.estado || 'Disponible',
                    imagenActual: item.imagen,
                    quitarImagen: false
                };
                this.modal.show();
            },
            onFileChange(e) {
                const file = e.target.files?.[0] || null;
                this.archivo = file;
                this.previewUrl = file ? URL.createObjectURL(file) : '';
            },
            async guardar() {
                this.guardando = true;
                this.errores = {};
                this.errorGeneral = '';

                try {
                    const fd = new FormData();
                    fd.append('__RequestVerificationToken', token);
                    fd.append('IdStock', this.form.idStock);
                    fd.append('Nombre', this.form.nombre);
                    fd.append('Categoria', this.form.categoria);
                    fd.append('Cantidad', this.form.cantidad);
                    fd.append('PrecioUnitario', String(this.form.precioUnitario).replace('.', ','));
                    fd.append('Descripcion', this.form.descripcion || '');
                    fd.append('Estado', this.form.estado || 'Disponible');
                    fd.append('quitarImagen', this.form.quitarImagen ? 'true' : 'false');
                    if (this.archivo) fd.append('imagenArchivo', this.archivo);

                    const url = this.form.idStock ? `/Stock/Editar/${this.form.idStock}` : '/Stock/Crear';
                    const resp = await fetch(url, { method: 'POST', body: fd });
                    const data = await resp.json().catch(() => ({}));

                    if (!resp.ok) {
                        if (data.errores) {
                            this.errores = data.errores;
                            const conocidos = ['Nombre', 'Categoria', 'Estado', 'Cantidad', 'PrecioUnitario', 'Descripcion', 'imagenArchivo'];
                            const extras = Object.entries(data.errores)
                                .filter(([k]) => !conocidos.includes(k))
                                .map(([k, v]) => `${k || 'Error'}: ${v}`);
                            if (extras.length > 0) this.errorGeneral = extras.join(' | ');
                        } else {
                            this.errorGeneral = data.error || `Error HTTP ${resp.status}: no se pudo guardar el ítem.`;
                        }
                        return;
                    }

                    const esEdicion = this.form.idStock > 0;
                    this.modal.hide();
                    this.mostrarMensaje('ok', esEdicion ? 'Ítem actualizado correctamente.' : 'Ítem creado correctamente.');
                    await this.cargarCategorias();
                    await this.cargar(esEdicion ? this.paginacion.paginaActual : 1);
                } catch (err) {
                    this.errorGeneral = `Error de red o JS: ${err.message}`;
                } finally {
                    this.guardando = false;
                }
            },
            async eliminar(item) {
                if (!confirm(`¿Dar de baja "${item.nombre}" del stock?`)) return;

                const fd = new FormData();
                fd.append('__RequestVerificationToken', token);
                const resp = await fetch(`/Stock/Eliminar/${item.idStock}`, { method: 'POST', body: fd });
                if (!resp.ok) {
                    const data = await resp.json().catch(() => ({}));
                    this.mostrarMensaje('error', data.error || 'No se pudo dar de baja el ítem.');
                    return;
                }

                this.mostrarMensaje('ok', 'Ítem dado de baja correctamente.');
                await this.cargarCategorias();
                await this.cargar(this.paginacion.paginaActual);
            },
            mostrarMensaje(tipo, texto) {
                this.mensaje = { tipo, texto };
            },
            formatearPrecio(valor) {
                return Number(valor || 0).toLocaleString('es-AR', { style: 'currency', currency: 'ARS' });
            }
        },
        template: `
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h2 class="h4 mb-0">Stock / Insumos</h2>
                <button type="button" class="btn btn-primary" @click="abrirCrear">+ Nuevo ítem</button>
            </div>

            <div v-if="mensaje.texto" :class="['alert', 'py-2', mensaje.tipo === 'ok' ? 'alert-success' : 'alert-danger', 'd-flex', 'justify-content-between', 'align-items-center']">
                <span>{{ mensaje.texto }}</span>
                <button type="button" class="btn-close btn-sm" @click="mensaje.texto = ''"></button>
            </div>

            <div class="card shadow-sm">
                <div class="card-body">
                    <div class="row g-2 mb-3 align-items-center">
                        <div class="col-md-3">
                            <input type="search" v-model="filtros.q" @input="buscarConDebounce" class="form-control" placeholder="Buscar nombre, categoría..." />
                        </div>
                        <div class="col-md-3">
                            <select v-model="filtros.categoria" @change="cargar(1)" class="form-select">
                                <option value="">-- Todas las categorías --</option>
                                <option v-for="cat in categorias" :key="cat" :value="cat">{{ cat }}</option>
                            </select>
                        </div>
                        <div class="col-md-2">
                            <select v-model="filtros.estado" @change="cargar(1)" class="form-select">
                                <option value="">-- Todos --</option>
                                <option value="Disponible">Disponible</option>
                                <option value="Sin stock">Sin stock</option>
                                <option value="Reservado">Reservado</option>
                            </select>
                        </div>
                        <div class="col-md-2">
                            <div class="form-check">
                                <input type="checkbox" id="chkStockBajo" v-model="filtros.soloStockBajo" @change="cargar(1)" class="form-check-input" />
                                <label for="chkStockBajo" class="form-check-label small">Stock bajo (≤ 5)</label>
                            </div>
                        </div>
                        <div class="col-md-2 text-md-end text-muted small">
                            Total: {{ paginacion.totalRegistros }} ítem(s)
                        </div>
                    </div>

                    <div class="table-responsive">
                        <table class="table table-hover align-middle mb-0">
                            <thead class="table-light">
                                <tr>
                                    <th style="width: 64px;">Imagen</th>
                                    <th>Nombre / Descripción</th>
                                    <th>Categoría</th>
                                    <th class="text-center">Cantidad</th>
                                    <th class="text-center">Estado</th>
                                    <th class="text-end">Precio unit.</th>
                                    <th class="text-end">Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-if="cargando">
                                    <td colspan="7" class="text-center text-muted py-4">Cargando stock...</td>
                                </tr>
                                <tr v-else-if="items.length === 0">
                                    <td colspan="7" class="text-center text-muted py-4">No se encontraron ítems.</td>
                                </tr>
                                <tr v-else v-for="item in items" :key="item.idStock">
                                    <td>
                                        <img v-if="item.imagen" :src="item.imagen" alt="Imagen" class="rounded border" style="width: 48px; height: 48px; object-fit: cover;" />
                                        <div v-else class="rounded border bg-light text-muted d-flex align-items-center justify-content-center small" style="width: 48px; height: 48px;">S/I</div>
                                    </td>
                                    <td>
                                        <div class="fw-semibold">{{ item.nombre }}</div>
                                        <div class="small text-muted">{{ item.descripcion || '-' }}</div>
                                    </td>
                                    <td><span class="badge bg-light text-dark border">{{ item.categoria }}</span></td>
                                    <td class="text-center">
                                        <span :class="['badge', item.stockBajo ? 'bg-danger' : 'bg-success-subtle text-success border border-success-subtle']">
                                            {{ item.cantidad }}
                                        </span>
                                    </td>
                                    <td class="text-center">
                                        <span class="badge bg-light text-dark border">{{ item.estado }}</span>
                                    </td>
                                    <td class="text-end">{{ formatearPrecio(item.precioUnitario) }}</td>
                                    <td class="text-end text-nowrap">
                                        <button type="button" class="btn btn-sm btn-outline-primary me-1" @click="abrirEditar(item)">Editar</button>
                                        <button v-if="esAdmin" type="button" class="btn btn-sm btn-outline-danger" @click="eliminar(item)">Baja</button>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>

                    <nav class="mt-3" v-if="paginacion.totalPaginas > 1" aria-label="Paginación de stock">
                        <ul class="pagination pagination-sm justify-content-end mb-0">
                            <li :class="['page-item', paginacion.paginaActual <= 1 ? 'disabled' : '']">
                                <button type="button" class="page-link" @click="cargar(paginacion.paginaActual - 1)">Anterior</button>
                            </li>
                            <li v-for="p in paginacion.totalPaginas" :key="p" :class="['page-item', p === paginacion.paginaActual ? 'active' : '']">
                                <button type="button" class="page-link" @click="cargar(p)">{{ p }}</button>
                            </li>
                            <li :class="['page-item', paginacion.paginaActual >= paginacion.totalPaginas ? 'disabled' : '']">
                                <button type="button" class="page-link" @click="cargar(paginacion.paginaActual + 1)">Siguiente</button>
                            </li>
                        </ul>
                    </nav>
                </div>
            </div>

            <!-- Modal Crear / Editar -->
            <div class="modal fade" ref="modalEl" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <form @submit.prevent="guardar" novalidate>
                            <div class="modal-header">
                                <h5 class="modal-title fs-6">{{ form.idStock ? 'Editar ítem de stock' : 'Nuevo ítem de stock' }}</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                            </div>
                            <div class="modal-body">
                                <div v-if="errorGeneral" class="alert alert-danger py-2 small">{{ errorGeneral }}</div>

                                <div class="row g-3">
                                    <div class="col-12">
                                        <label class="form-label">Nombre</label>
                                        <input type="text" v-model="form.nombre" class="form-control" maxlength="120" />
                                        <div v-if="errores.Nombre" class="text-danger small">{{ errores.Nombre }}</div>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">Categoría</label>
                                        <input type="text" v-model="form.categoria" list="listaCategorias" class="form-control" maxlength="60" placeholder="Ej.: Almacenamiento" />
                                        <datalist id="listaCategorias">
                                            <option v-for="cat in categorias" :key="cat" :value="cat"></option>
                                        </datalist>
                                        <div v-if="errores.Categoria" class="text-danger small">{{ errores.Categoria }}</div>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">Estado</label>
                                        <select v-model="form.estado" class="form-select">
                                            <option value="Disponible">Disponible</option>
                                            <option value="Sin stock">Sin stock</option>
                                            <option value="Reservado">Reservado</option>
                                        </select>
                                        <div v-if="errores.Estado" class="text-danger small">{{ errores.Estado }}</div>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">Cantidad actual</label>
                                        <input type="number" v-model="form.cantidad" min="0" class="form-control" />
                                        <div v-if="errores.Cantidad" class="text-danger small">{{ errores.Cantidad }}</div>
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label">Precio unitario ($)</label>
                                        <input type="number" v-model="form.precioUnitario" step="0.01" min="0" class="form-control" />
                                        <div v-if="errores.PrecioUnitario" class="text-danger small">{{ errores.PrecioUnitario }}</div>
                                    </div>
                                    <div class="col-12">
                                        <label class="form-label">Descripción (opcional)</label>
                                        <input type="text" v-model="form.descripcion" class="form-control" maxlength="255" placeholder="Ej.: Unidad 2.5 pulgadas" />
                                        <div v-if="errores.Descripcion" class="text-danger small">{{ errores.Descripcion }}</div>
                                    </div>
                                    <div class="col-12">
                                        <label class="form-label">Imagen (opcional, JPG/PNG/WEBP máx. 2 MB)</label>
                                        <div v-if="form.imagenActual && !form.quitarImagen" class="d-flex align-items-center gap-3 mb-2">
                                            <img :src="form.imagenActual" alt="Imagen actual" class="rounded border" style="width: 72px; height: 72px; object-fit: cover;" />
                                            <div class="form-check">
                                                <input type="checkbox" id="chkQuitarImagen" v-model="form.quitarImagen" class="form-check-input" />
                                                <label for="chkQuitarImagen" class="form-check-label text-danger small">Quitar imagen actual</label>
                                            </div>
                                        </div>
                                        <input type="file" ref="fileInput" @change="onFileChange" class="form-control" accept=".jpg,.jpeg,.png,.webp" />
                                        <div v-if="errores.imagenArchivo" class="text-danger small">{{ errores.imagenArchivo }}</div>
                                        <div v-if="previewUrl" class="mt-2">
                                            <div class="small text-muted mb-1">Vista previa:</div>
                                            <img :src="previewUrl" alt="Vista previa" class="rounded border" style="width: 72px; height: 72px; object-fit: cover;" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                                <button type="button" class="btn btn-primary" :disabled="guardando" @click="guardar">
                                    {{ guardando ? 'Guardando...' : (form.idStock ? 'Guardar cambios' : 'Crear ítem') }}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        `
    }).mount(root);
})();