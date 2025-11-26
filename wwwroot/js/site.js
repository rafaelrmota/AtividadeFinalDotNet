document.addEventListener('DOMContentLoaded', function () {
    // Inicializar tooltips do Bootstrap
    initializeBootstrapTooltips();
    
    // Adicionar animação ao carregar elementos
    addLoadingAnimation();
});

/**
 * Inicializa tooltips do Bootstrap 5
 */
function initializeBootstrapTooltips() {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

/**
 * Adiciona efeito de loading aos elementos
 */
function addLoadingAnimation() {
    const loadingElements = document.querySelectorAll('[data-loading]');
    loadingElements.forEach(element => {
        element.addEventListener('click', function () {
            const button = this;
            if (button.tagName === 'BUTTON' || button.tagName === 'A') {
                const originalText = button.innerHTML;
                button.disabled = true;
                button.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Carregando...';
                
                setTimeout(() => {
                    button.disabled = false;
                    button.innerHTML = originalText;
                }, 3000);
            }
        });
    });
}

/**
 * Formata valor de moeda para exibição
 * @param {number} value - Valor a formatar
 * @returns {string} Valor formatado em Real
 */
function formatCurrency(value) {
    return new Intl.NumberFormat('pt-BR', {
        style: 'currency',
        currency: 'BRL'
    }).format(value);
}

/**
 * Formata data para padrão brasileiro
 * @param {string} dateString - Data em string
 * @returns {string} Data formatada
 */
function formatDate(dateString) {
    return new Intl.DateTimeFormat('pt-BR').format(new Date(dateString));
}

/**
 * Validar se string é vazia ou apenas espaços
 * @param {string} str - String a validar
 * @returns {boolean} True se vazia
 */
function isEmptyOrWhitespace(str) {
    return !str || str.trim().length === 0;
}
