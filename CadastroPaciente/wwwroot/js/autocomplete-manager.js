function setupAutocomplete(tableId, inputId, config) {
    const searchInput = document.getElementById(inputId);
    const table = document.getElementById(tableId);
    if (!searchInput || !table) return;

    const tableRows = table.querySelectorAll('tbody .table-row');
    const searchWrapper = searchInput.parentElement;
    
    let autocompleteContainer = searchWrapper.querySelector('.autocomplete-list');
    if (!autocompleteContainer) {
        autocompleteContainer = document.createElement('div');
        autocompleteContainer.className = 'autocomplete-list';
        searchWrapper.appendChild(autocompleteContainer);
    }

    searchInput.addEventListener('input', function() {
        const val = this.value.trim().toLowerCase();
        const filterNumbers = val.replace(/\D/g, '');
        
        if (!val) {
            autocompleteContainer.innerHTML = '';
            autocompleteContainer.style.display = 'none';
            return;
        }

        // Set para rastrear combinações únicas exibidas e evitar duplicatas no balão
        const itemsGerados = new Set();
        const fragment = document.createDocumentFragment();
        let hasResults = false;

        tableRows.forEach(row => {
            const cells = Array.from(row.cells);
            
            // Pesquisa ampla em todas as células da linha
            const matches = cells.some(cell => {
                const text = cell.innerText.toLowerCase();
                const cleanText = cell.innerText.replace(/\D/g, '');
                return text.includes(val) || (filterNumbers && cleanText.includes(filterNumbers));
            });
            
            if (matches) {
                const primaryText = cells[config.mainCellIndex] ? cells[config.mainCellIndex].innerText.trim() : '';
                const secondaryText = cells[config.subCellIndex] ? cells[config.subCellIndex].innerText.trim() : '';
                
                // Chave única para identificar se esse par visual já foi adicionado
                const chaveUnica = `${primaryText}|${secondaryText}`.toLowerCase();
                
                if (!itemsGerados.has(chaveUnica)) {
                    itemsGerados.add(chaveUnica);
                    hasResults = true;

                    const itemDiv = document.createElement('div');
                    itemDiv.className = 'autocomplete-item';
                    
                    const displaySecondary = secondaryText.length > 40 ? secondaryText.substring(0, 37) + '...' : secondaryText;
                    
                    itemDiv.innerHTML = `<span class="text-truncate-single" title="${primaryText}">${primaryText}</span> 
                                         <span class="autocomplete-cid-badge" title="${secondaryText}">${displaySecondary}</span>`;
                    
                    itemDiv.addEventListener('click', function() {
                        searchInput.value = primaryText;
                        autocompleteContainer.innerHTML = '';
                        autocompleteContainer.style.display = 'none';
                        searchInput.dispatchEvent(new Event('input'));
                    });
                    
                    fragment.appendChild(itemDiv);
                }
            }
        });

        // Limpa e atualiza o DOM de uma vez só para evitar o "flick" branco
        autocompleteContainer.innerHTML = '';
        if (hasResults) {
            autocompleteContainer.appendChild(fragment);
            autocompleteContainer.style.display = 'block';
        } else {
            autocompleteContainer.style.display = 'none';
        }
    });

    document.addEventListener('click', (e) => { 
        if (!searchWrapper.contains(e.target)) {
            autocompleteContainer.innerHTML = '';
            autocompleteContainer.style.display = 'none';
        }
    });
}