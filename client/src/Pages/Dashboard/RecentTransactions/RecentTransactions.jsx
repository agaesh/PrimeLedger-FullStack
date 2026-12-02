import { useState } from "react";
import { Search } from "lucide-react";
import DashboardPanel from "../DashboardPanel/DashboardPanel";
import "./RecentTransactions.css";

function RecentTransactions({ transactions }) {
    const [searchTerm, setSearchTerm] = useState("");
    const [documentType, setDocumentType] = useState("all");
    const documentTypes = [...new Set(transactions.map((item) => item.type))]
        .sort((left, right) => left.localeCompare(right));
    const normalizedSearch = searchTerm.trim().toLowerCase();
    const filteredTransactions = transactions.filter((item) => {
        const matchesDocumentType = documentType === "all" || item.type === documentType;
        const searchableText = [
            item.reference,
            item.description,
            item.type,
            item.amount,
            item.status,
        ].join(" ").toLowerCase();

        return matchesDocumentType && searchableText.includes(normalizedSearch);
    });

    return (
        <section className="dashboard-section">
            <h3>Recent Transactions</h3>

            <div className="transaction-toolbar">
                <label className="transaction-search">
                    <Search className="transaction-search-icon" size={17} aria-hidden="true" />
                    <input
                        type="search"
                        value={searchTerm}
                        onChange={(event) => setSearchTerm(event.target.value)}
                        placeholder="Search reference, customer, supplier..."
                        aria-label="Search recent transactions"
                    />
                </label>

                <label className="transaction-filter">
                    <span>Document type</span>
                    <select
                        value={documentType}
                        onChange={(event) => setDocumentType(event.target.value)}
                        aria-label="Filter by document type"
                    >
                        <option value="all">All document types</option>
                        {documentTypes.map((type) => (
                            <option key={type} value={type}>{type}</option>
                        ))}
                    </select>
                </label>

                <span className="transaction-result-count" aria-live="polite">
                    {filteredTransactions.length} of {transactions.length}
                </span>
            </div>

            <DashboardPanel className="table-panel">
                <table className="dashboard-table">
                    <thead>
                        <tr>
                            <th>Reference</th>
                            <th>Customer / Supplier</th>
                            <th>Type</th>
                            <th>Amount</th>
                            <th>Status</th>
                        </tr>
                    </thead>

                    <tbody>
                        {filteredTransactions.length > 0 ? (
                            filteredTransactions.map((item) => (
                                <tr key={item.reference}>
                                    <td className="transaction-reference">{item.reference}</td>
                                    <td className="transaction-party">{item.description}</td>
                                    <td className="transaction-type">{item.type}</td>
                                    <td className="transaction-amount">{item.amount}</td>
                                    <td className="transaction-status">
                                        <span className={`status-badge ${item.status.toLowerCase()}`}>
                                            {item.status}
                                        </span>
                                    </td>
                                </tr>
                            ))
                        ) : (
                            <tr>
                                <td className="transaction-empty" colSpan={5}>
                                    No transactions match your search or document type.
                                </td>
                            </tr>
                        )}
                    </tbody>
                </table>
            </DashboardPanel>
        </section>
    );
}

export default RecentTransactions;
