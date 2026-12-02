import "./DashboardPanel.css";

function DashboardPanel({ children, className = "" }) {
    return (
        <div className={`dashboard-panel ${className}`.trim()}>
            {children}
        </div>
    );
}

export default DashboardPanel;
