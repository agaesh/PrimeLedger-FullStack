import { ArrowRight } from "lucide-react";
import "./PendingActions.css";

function PendingActions({ actions }) {
    return (
        <section className="dashboard-section">
            <h3>Pending Actions</h3>

            <div className="stats-grid pending-action-grid">
                {actions.map((item) => {
                    const Icon = item.icon;

                    return (
                        <article
                            className={`pending-action-card pending-action-card--${item.type}`}
                            key={item.type}
                        >
                            <div className="pending-action-header">
                                <span className="pending-action-title">{item.title}</span>
                                <Icon className="pending-action-icon" aria-hidden="true" />
                            </div>
                            <h2 className="pending-action-count">{item.count}</h2>
                            <div className="pending-action-footer">
                                <small>{item.description}</small>
                                <span className="pending-action-review">
                                    Review
                                    <ArrowRight size={14} aria-hidden="true" />
                                </span>
                            </div>
                        </article>
                    );
                })}
            </div>
        </section>
    );
}

export default PendingActions;
