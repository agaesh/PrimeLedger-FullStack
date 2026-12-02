import "./Dashboard.css";
import dashboardData from "./dashboardData";
import DashboardHeader from "./DashboardHeader/DashboardHeader";
import FinancialOverview from "./FinancialOverview/FinancialOverview";
import PendingActions from "./PendingActions/PendingActions";
import QuickActions from "./QuickActions/QuickActions";
import ReceivablesPayables from "./ReceivablesPayables/ReceivablesPayables";
import RecentActivities from "./RecentActivities/RecentActivities";
import RecentTransactions from "./RecentTransactions/RecentTransactions";

function Dashboard() {
    return (
        <div className="dashboard">
            <DashboardHeader />
            <QuickActions />
            <PendingActions actions={dashboardData.pendingActions} />
            <FinancialOverview financials={dashboardData.financials} />
            <ReceivablesPayables
                receivables={dashboardData.receivables}
                payables={dashboardData.payables}
            />
            <RecentTransactions transactions={dashboardData.transactions} />
            <RecentActivities activities={dashboardData.activities} />
        </div>
    );
}

export default Dashboard;
