document.addEventListener("DOMContentLoaded", function() {
    
    // Filtro instantâneo global por input text
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
        searchInput.addEventListener('input', function() {
            const filter = this.value.toLowerCase().trim();
            const table = document.querySelector('.modern-table');
            if (!table) return;
            
            table.querySelectorAll('tbody .table-row').forEach(row => {
                row.style.display = row.innerText.toLowerCase().includes(filter) ? '' : 'none';
            });
        });
    }

    // Funções utilitárias de extração de valores da tabela
    const getCellValue = (tr, idx) => tr.children[idx].innerText || tr.children[idx].textContent;
    const parseValue = (v) => {
        v = v.trim();
        const clean = v.replace(/[^\d.,-]/g, '').replace(',', '.');
        if (clean !== "" && !isNaN(clean)) return parseFloat(clean);
        return v.toLowerCase();
    };

    const comparer = (idx, asc) => (a, b) => {
        const valA = parseValue(getCellValue(asc ? a : b, idx));
        const valB = parseValue(getCellValue(asc ? b : a, idx));
        return valA !== '' && valB !== '' && !isNaN(valA) && !isNaN(valB) 
            ? valA - valB 
            : valA.toString().localeCompare(valB.toString());
    };

    // Motor de Ordenação com 3 Estados (Default -> Asc -> Desc -> Default)
    document.querySelectorAll('.modern-table th:not(.no-sort)').forEach(th => {
        th.addEventListener('click', function() {
            const table = th.closest('table');
            const tbody = table.querySelector('tbody');
            const rows = Array.from(tbody.querySelectorAll('.table-row'));
            if (rows.length === 0) return;

            // Se for a primeira vez ordenando essa tabela, guarda a ordem inicial nativa do banco
            if (!table.hasAttribute('data-has-stored-order')) {
                rows.forEach((tr, index) => tr.setAttribute('data-original-index', index));
                table.setAttribute('data-has-stored-order', 'true');
            }

            const columnIndex = Array.from(this.parentNode.children).indexOf(this);
            
            if (!this.classList.contains('sort-asc') && !this.classList.contains('sort-desc')) {
                // Estado 1: Inativo -> Muda para ASC (Crescente)
                table.querySelectorAll('th').forEach(h => h.classList.remove('sort-asc', 'sort-desc'));
                this.classList.add('sort-asc');
                rows.sort(comparer(columnIndex, true)).forEach(tr => tbody.appendChild(tr));
            } 
            else if (this.classList.contains('sort-asc')) {
                // Estado 2: ASC -> Muda para DESC (Decrescente)
                this.classList.remove('sort-asc');
                this.classList.add('sort-desc');
                rows.sort(comparer(columnIndex, false)).forEach(tr => tbody.appendChild(tr));
            } 
            else {
                // Estado 3: DESC -> Retorna para o Estado Padrão (Default)
                this.classList.remove('sort-desc');
                table.querySelectorAll('th').forEach(h => h.classList.remove('sort-asc', 'sort-desc'));
                
                // Restaura o índice do array original baseado no atributo salvo
                rows.sort((a, b) => {
                    return parseInt(a.getAttribute('data-original-index')) - parseInt(b.getAttribute('data-original-index'));
                }).forEach(tr => tbody.appendChild(tr));
            }
        });
    });
});