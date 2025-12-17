
let _debounceTimer = null;

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function buscarPorCodigo(codigo) {
    clearTimeout(_debounceTimer);
    const valor = (codigo || '').trim();

    _debounceTimer = setTimeout(() => {
        const tablaCuerpo = document.getElementById('tablaCuerpo');
        if (!tablaCuerpo) return;

        if (valor.length >= 1) {
            fetch(`/Tractor/BuscarPorCodigo?codigo=${encodeURIComponent(valor)}`)
                .then(response => {
                    if (!response.ok) throw new Error('Error en la respuesta del servidor');
                    return response.json();
                })
                .then(data => {
                    console.log('Datos recibidos:', data); 
                    mostrarResultadosFiltrados(data);
                })
                .catch(error => {
                    console.error('Error:', error);
                    tablaCuerpo.innerHTML = '<tr><td colspan="6" class="text-center text-danger">Error al buscar. Reintente.</td></tr>';
                });
        } else {
            window.location.reload();
        }
    }, 300);
}

function mostrarResultadosFiltrados(tractores) {
    const tablaCuerpo = document.getElementById('tablaCuerpo');
    if (!tablaCuerpo) return;

    if (!Array.isArray(tractores) || tractores.length === 0) {
        tablaCuerpo.innerHTML = '<tr><td colspan="6" class="text-center">No se encontraron resultados</td></tr>';
        return;
    }

    let html = '';
    tractores.forEach(t => {
        html += `<tr>
            <td>${escapeHtml(t.codigo)}</td>
            <td>${escapeHtml(t.marca)}</td>
            <td>${escapeHtml(t.serie)}</td>
            <td>`;

        
        if (t.foto && t.foto !== null && t.foto !== 'null' && t.foto.trim() !== '') {
            html += `<img src="/Imagenes/${encodeURIComponent(t.foto)}" alt="Foto" width="80" class="img-thumbnail" 
                     onerror="this.onerror=null; this.style.display='none'; this.parentElement.innerHTML='<span class=\'text-muted\'>Error foto</span>';" />`;
        } else {
            html += '<span class="text-muted">Sin foto</span>';
        }

        html += `</td>
            <td>
                <span class="badge ${t.estado ? 'bg-success' : 'bg-danger'}">
                    ${t.estado ? 'Activo' : 'Inactivo'}
                </span>
            </td>
            <td>
                <a href="/Tractor/Editar/${encodeURIComponent(t.tractorId)}" class="btn btn-sm btn-secondary">Editar</a>
                <a href="/Tractor/Detalles/${encodeURIComponent(t.tractorId)}" class="btn btn-sm btn-info">Detalles</a>
            </td>
        </tr>`;
    });

    tablaCuerpo.innerHTML = html;
}