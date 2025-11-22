// OrderConfirmation.js - Script pour améliorer l'expérience utilisateur

document.addEventListener('DOMContentLoaded', function () {

    // Wrapper le contenu existant dans un container
    wrapContent();

    // Ajouter des informations supplémentaires
    addAdditionalInfo();

    // Ajouter des boutons d'action
    addActionButtons();

    // Ajouter des animations aux éléments
    animateElements();

    // Ajouter la fonctionnalité d'impression
    addPrintButton();
});

// Fonction pour wrapper le contenu dans un container
function wrapContent() {
    const h1 = document.querySelector('h1');
    const p = document.querySelector('body > p');
    const orderDetails = document.querySelector('.order-details');

    if (h1 && orderDetails) {
        // Créer un container
        const container = document.createElement('div');
        container.className = 'container';

        // Déplacer les éléments dans le container
        const parent = h1.parentNode;
        parent.insertBefore(container, h1);

        container.appendChild(h1);
        if (p) container.appendChild(p);
        container.appendChild(orderDetails);
    }
}

// Fonction pour ajouter des informations supplémentaires
function addAdditionalInfo() {
    const orderDetails = document.querySelector('.order-details');

    if (orderDetails) {
        const infoDiv = document.createElement('div');
        infoDiv.className = 'additional-info';
        infoDiv.innerHTML = `
            <h3>📌 Prochaines étapes</h3>
            <ul>
                <li>Un email de confirmation a été envoyé à votre adresse</li>
                <li>Vous serez notifié lors de l'expédition de votre commande</li>
                <li>Délai de livraison estimé : 3-5 jours ouvrables</li>
                <li>Notre service client est disponible pour toute question</li>
            </ul>
        `;

        orderDetails.parentNode.insertBefore(infoDiv, orderDetails.nextSibling);
    }
}

// Fonction pour ajouter des boutons d'action
function addActionButtons() {
    const container = document.querySelector('.container');

    if (container) {
        const buttonsDiv = document.createElement('div');
        buttonsDiv.className = 'action-buttons';
        buttonsDiv.innerHTML = `
            <a href="/Orders" class="btn btn-primary">📦 Voir mes commandes</a>
            <a href="/" class="btn btn-secondary">🛍️ Continuer mes achats</a>
            <button onclick="window.print()" class="btn btn-secondary">🖨️ Imprimer</button>
        `;

        container.appendChild(buttonsDiv);
    }
}

// Fonction pour ajouter des animations
function animateElements() {
    const detailRows = document.querySelectorAll('.detail-row');

    detailRows.forEach((row, index) => {
        row.style.opacity = '0';
        row.style.transform = 'translateY(20px)';

        setTimeout(() => {
            row.style.transition = 'all 0.5s ease';
            row.style.opacity = '1';
            row.style.transform = 'translateY(0)';
        }, 100 * index);
    });
}

// Fonction pour ajouter un bouton d'impression stylisé
function addPrintButton() {
    // Ajouter des styles pour l'impression
    const style = document.createElement('style');
    style.textContent = `
        @media print {
            body {
                background: white;
                padding: 0;
            }
            .container {
                box-shadow: none;
                margin: 0;
            }
            .action-buttons {
                display: none !important;
            }
            .detail-row {
                page-break-inside: avoid;
            }
        }
    `;
    document.head.appendChild(style);
}

// Fonction pour copier le numéro de commande
function copyOrderNumber() {
    const orderNumber = document.querySelector('.detail-row:first-of-type .detail-value');

    if (orderNumber) {
        const textArea = document.createElement('textarea');
        textArea.value = orderNumber.textContent;
        document.body.appendChild(textArea);
        textArea.select();

        try {
            document.execCommand('copy');

            // Afficher une notification
            showNotification('Numéro de commande copié !');
        } catch (err) {
            console.error('Erreur lors de la copie:', err);
        }

        document.body.removeChild(textArea);
    }
}

// Fonction pour afficher une notification
function showNotification(message) {
    const notification = document.createElement('div');
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: #4caf50;
        color: white;
        padding: 15px 25px;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.2);
        z-index: 1000;
        animation: slideInRight 0.3s ease;
    `;
    notification.textContent = message;

    document.body.appendChild(notification);

    setTimeout(() => {
        notification.style.animation = 'slideOutRight 0.3s ease';
        setTimeout(() => {
            document.body.removeChild(notification);
        }, 300);
    }, 3000);
}

// Ajouter les animations CSS pour les notifications
const animationStyles = document.createElement('style');
animationStyles.textContent = `
    @keyframes slideInRight {
        from {
            transform: translateX(400px);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    
    @keyframes slideOutRight {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(400px);
            opacity: 0;
        }
    }
`;
document.head.appendChild(animationStyles);

// Ajouter la fonctionnalité de copie au clic sur le numéro de commande
setTimeout(() => {
    const orderNumberElement = document.querySelector('.detail-row:first-of-type .detail-value');
    if (orderNumberElement) {
        orderNumberElement.style.cursor = 'pointer';
        orderNumberElement.title = 'Cliquer pour copier';
        orderNumberElement.addEventListener('click', copyOrderNumber);
    }
}, 500);