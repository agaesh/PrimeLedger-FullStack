import { ArrowDownLeft, ArrowUpRight } from "lucide-react";
import "./ReceivablesPayables.css";

function BalancePanel({ title, description, type, balances, Icon }) {
    return (
        <article className={`balance-card balance-card--${type}`}>
            <div className="balance-card-header">
                <div className="balance-card-icon">
                    <Icon size={20} aria-hidden="true" />
                </div>
                <div className="balance-card-heading">
                    <h4>{title}</h4>
                    <p>{description}</p>
                </div>
            </div>

            <div className="balance-card-total">
                <span>Total outstanding</span>
                <h2>{balances.total}</h2>
            </div>

            <div className="balance-card-breakdown">
                <div className="balance-detail">
                    <span>Current outstanding</span>
                    <strong>{balances.current}</strong>
                </div>
                <div className="balance-detail balance-detail--overdue">
                    <span>Overdue</span>
                    <strong>{balances.overdue}</strong>
                </div>
            </div>
        </article>
    );
}

function ReceivablesPayables({ receivables, payables }) {
    return (
        <section className="dashboard-section">
            <h3>Receivables &amp; Payables</h3>

            <div className="dashboard-content">
                <BalancePanel
                    title="Accounts Receivable"
                    description="Customer balances awaiting payment"
                    type="receivable"
                    balances={receivables}
                    Icon={ArrowDownLeft}
                />
                <BalancePanel
                    title="Accounts Payable"
                    description="Supplier bills due for payment"
                    type="payable"
                    balances={payables}
                    Icon={ArrowUpRight}
                />
            </div>
        </section>
    );
}

export default ReceivablesPayables;
