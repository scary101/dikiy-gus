// Infinite scroll functionality
window.infiniteScroll = {
    init: function (dotNetReference) {
        this.dotNetReference = dotNetReference;
        this.isLoading = false;
        this.hasMoreData = true;
        this.scrollHandler = null;
        
        // Throttle scroll events for better performance
        let scrollTimeout;
        this.scrollHandler = () => {
            if (scrollTimeout) {
                clearTimeout(scrollTimeout);
            }
            
            scrollTimeout = setTimeout(() => {
                this.checkScrollPosition();
            }, 100);
        };
        
        window.addEventListener('scroll', this.scrollHandler);
    },
    
    checkScrollPosition: function () {
        if (this.isLoading || !this.hasMoreData) return;
        
        const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
        const windowHeight = window.innerHeight;
        const documentHeight = document.documentElement.scrollHeight;
        
        // Load more when user is 200px from bottom
        if (scrollTop + windowHeight >= documentHeight - 200) {
            this.loadMore();
        }
    },
    
    loadMore: async function () {
        if (this.isLoading || !this.hasMoreData) return;
        
        this.isLoading = true;
        try {
            const result = await this.dotNetReference.invokeMethodAsync('LoadMoreProducts');
            // Если метод вернул false, значит больше данных нет
            if (result === false) {
                this.hasMoreData = false;
            }
        } catch (error) {
            console.error('Error loading more products:', error);
            this.hasMoreData = false;
        } finally {
            this.isLoading = false;
        }
    },
    
    setHasMoreData: function (value) {
        this.hasMoreData = value;
    },
    
    dispose: function () {
        if (this.scrollHandler) {
            window.removeEventListener('scroll', this.scrollHandler);
        }
    }
};
