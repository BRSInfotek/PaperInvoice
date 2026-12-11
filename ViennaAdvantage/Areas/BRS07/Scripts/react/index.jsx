import React from 'react';
import ReactDOM from 'react-dom/client';
 
//ViennaAdvantage Replace with module prefix
 
// Ensure ViennaAdvantage namespace and dependencies are available
window.ViennaAdvantage = window.ViennaAdvantage || {};
(function (ViennaAdvantage, $) {
    // Ensure ViennaAdvantage.React namespace is initialized
    ViennaAdvantage.React = ViennaAdvantage.React || {};
 
    // Constructor function for ViennaAdvantage.React
    ViennaAdvantage.React = function () {
        this.listener=null;
    };
 
    // Initialize method to render React component dynamically
    ViennaAdvantage.React.prototype.init = function (windowNo, frame, additionalInfo) {
        this.windowNo = windowNo;
        this.frame = frame;
        this.additionalInfo = additionalInfo;
        var componentName = frame.componentName;
        let self = this;
        // Lazy load the component based on componentName
        const MyComponent = React.lazy(() => import(`./pages/${componentName}`));
 
        // Render the component with Suspense for fallback
        ReactDOM.createRoot(frame.getContentGrid()[0]).render(
			<React.Suspense fallback={<div>Loading...</div>}>
			<MyComponent self={self} />
			</React.Suspense>
        );
    };
 
    ViennaAdvantage.React.prototype.widgetFirevalueChanged = function (value) {
        // this.getRoot().trigger('widgetFirevalueChanged', value); // Trigger custom event with the value
        if (this.listener)
            this.listener.widgetFirevalueChanged(value);
    };
 
    ViennaAdvantage.React.prototype.addChangeListener = function (listener) {
        this.listener = listener;
    }
 
})(ViennaAdvantage, jQuery);