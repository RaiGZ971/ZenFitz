// Simple interactive features for ZenFitz

document.addEventListener('DOMContentLoaded', function() {
    
    // Simple hover effect for stat cards
    const statCards = document.querySelectorAll('.zen-stat-card');
    statCards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.opacity = '0.9';
        });
        card.addEventListener('mouseleave', function() {
            this.style.opacity = '1';
        });
    });

    // Toggle goal completion
    const goalCards = document.querySelectorAll('.zen-goal-card');
    goalCards.forEach(card => {
        const btns = card.querySelectorAll('button');
        if (btns.length > 0) {
            btns[0].addEventListener('click', function(e) {
                e.preventDefault();
                card.classList.toggle('completed');
                this.textContent = card.classList.contains('completed') 
                    ? '✓ Completed' 
                    : 'Mark Complete';
            });
        }
    });

    // Simple form validation
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            const inputs = this.querySelectorAll('input[type="text"], input[type="number"]');
            let isValid = true;
            
            inputs.forEach(input => {
                if (!input.value.trim()) {
                    input.style.borderColor = '#e74c3c';
                    isValid = false;
                } else {
                    input.style.borderColor = '';
                }
            });
            
            if (!isValid) {
                e.preventDefault();
                alert('Please fill in all required fields');
            }
        });
    });

    console.log('ZenFitz app loaded!');
});
