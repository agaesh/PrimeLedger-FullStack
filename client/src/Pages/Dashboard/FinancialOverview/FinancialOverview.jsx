import "./FinancialOverview.css";

function FinancialOverview({ financials }) {
    return (
        <section className="dashboard-section">
            <h3>Financial Overview</h3>

            <div className="financial-overview-grid">
                {financials.map((item) => {
                    const Icon = item.icon;

                    return (
                        <article
                            className={`financial-card financial-card--${item.type}`}
                            key={item.type}
                        >
                            <div className="financial-card-header">
                                <span>{item.title}</span>
                                <Icon className="financial-card-icon" aria-hidden="true" />
                            </div>
                            <h2>{item.amount}</h2>
                            <small>{item.description}</small>
                        </article>
                    );
                })}
            </div>
        </section>
    );
}

export default FinancialOverview;
