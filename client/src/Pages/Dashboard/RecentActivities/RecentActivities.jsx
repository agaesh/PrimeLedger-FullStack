import DashboardPanel from "../DashboardPanel/DashboardPanel";
import "./RecentActivities.css";

function RecentActivities({ activities }) {
    return (
        <section className="dashboard-section">
            <h3>Recent Activities</h3>

            <DashboardPanel>
                <ul className="activity-list">
                    {activities.map((activity) => (
                        <li key={`${activity.title}-${activity.time}`}>
                            <div>
                                <strong>{activity.title}</strong>
                                <small>{activity.time}</small>
                            </div>
                        </li>
                    ))}
                </ul>
            </DashboardPanel>
        </section>
    );
}

export default RecentActivities;
