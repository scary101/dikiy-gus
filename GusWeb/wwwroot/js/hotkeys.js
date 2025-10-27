// Создаем глобальную систему горячих клавиш
window.hotkeys = {
    listeners: [],
    
    registerCallback: function (key, dotNetRef, methodName) {
        this.listeners.push({ 
            key, 
            dotNetRef: dotNetRef,
            methodName: methodName
        });
    },
    
    handleKeyDown: function (event) {
        const key = this.getKeyString(event);
        
        this.listeners.forEach(listener => {
            if (listener.key === key) {
                try {
                    listener.dotNetRef.invokeMethodAsync(listener.methodName);
                } catch (e) {
                    console.error('Error invoking method:', e);
                }
            }
        });
    },
    
    getKeyString: function (event) {
        let result = '';
        
        if (event.ctrlKey) result += 'Ctrl+';
        if (event.altKey) result += 'Alt+';
        if (event.shiftKey) result += 'Shift+';
        if (event.metaKey) result += 'Meta+';
        
        // Escape key
        if (event.key === 'Escape') {
            result += 'Escape';
        } else if (event.key.length === 1) {
            result += event.key.toUpperCase();
        } else {
            result += event.key;
        }
        
        return result;
    },
    
    showHelp: function () {
        alert('Горячие клавиши:\n\n' +
              'Ctrl + S - Сохранить форму\n' +
              'Esc - Закрыть модалку\n' +
              'Alt + N - Добавить новый товар\n' +
              'Ctrl + Q - Показать эту справку');
    }
};

// Инициализируем обработчик
document.addEventListener('keydown', function (event) {
    window.hotkeys.handleKeyDown(event);
});

