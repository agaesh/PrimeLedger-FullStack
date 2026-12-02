import "./QuickActions.css";

function QuickActions() {
    return (
        <div className="quick-button-group">
            <button className="button blue">+ Create PO</button>
            <button className="button green">+ Create SO</button>
            <button className="button purple">+ Create Invoice</button>
        </div>
    );
}

export default QuickActions;
