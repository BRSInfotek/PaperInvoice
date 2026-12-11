//NOTE:--    Please replace ViennaAdvantage with prefix of your module..
window.ViennaAdvantage = window.ViennaAdvantage || {};
; (function (ViennaAdvantage, $) {
    ViennaAdvantage.React = ViennaAdvantage.React || {};
    ViennaAdvantage.React = function () { }

    ViennaAdvantage.React.prototype.init = function (windowNo, frame, componetName) {

        const MyComponent = React.lazy(() => import('./Component/' + componetName));
        ReactDOM.render(
            <React.Suspense fallback={<div>Loading...</div>}>
                <MyComponent windowNo={windowNo} frame={frame} /></React.Suspense>,
            frame.getContentGrid()[0]
        );
    };
})(ViennaAdvantage, jQuery);

