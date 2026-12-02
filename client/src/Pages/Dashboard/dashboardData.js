import {
    CircleAlert,
    CreditCard,
    ClipboardList,
    Landmark,
    ReceiptText,
    TrendingUp,
    Wallet,
} from "lucide-react";

const dashboardData = {
    financials: [
        {
            title: "Total Revenue",
            amount: "RM 245,820",
            description: "+12.5% this month",
            type: "sales",
            icon: TrendingUp,
        },
        {
            title: "Cash & Bank Balance",
            amount: "RM 128,500",
            description: "Current available balance",
            type: "cash",
            icon: Wallet,
        },
        {
            title: "Accounts Receivable",
            amount: "RM 56,800",
            description: "24 outstanding invoices",
            type: "receivable",
            icon: ReceiptText,
        },
        {
            title: "Accounts Payable",
            amount: "RM 38,200",
            description: "12 pending payments",
            type: "payable",
            icon: CreditCard,
        },
    ],
    receivables: {
        total: "RM 56,800",
        current: "RM 32,000",
        overdue: "RM 24,800",
    },
    payables: {
        total: "RM 38,200",
        current: "RM 25,000",
        overdue: "RM 13,200",
    },
    pendingActions: [
        {
            title: "Overdue Customer Invoices",
            count: 12,
            type: "overdue",
            description: "Prioritize collections",
            icon: CircleAlert,
        },
        {
            title: "Unpaid Customer Invoices",
            count: 24,
            type: "unpaid",
            description: "Follow up on outstanding payments",
            icon: ReceiptText,
        },
        {
            title: "POs Awaiting Approval",
            count: 8,
            type: "approval",
            description: "Review purchase orders",
            icon: ClipboardList,
        },
        {
            title: "Pending Bank Reconciliation",
            count: 3,
            type: "reconciliation",
            description: "Complete bank matching",
            icon: Landmark,
        },
    ],
    transactions: [
        {
            reference: "INV-1001",
            description: "ABC Trading",
            type: "Sales Invoice",
            amount: "RM 5,800.00",
            status: "Unpaid",
        },
        {
            reference: "INV-1002",
            description: "XYZ Sdn Bhd",
            type: "Sales Invoice",
            amount: "RM 3,200.00",
            status: "Paid",
        },
        {
            reference: "PINV-1001",
            description: "Global Supplies",
            type: "Purchase Invoice",
            amount: "RM 2,450.00",
            status: "Pending",
        },
        {
            reference: "PO-1008",
            description: "Tech Supplies",
            type: "Purchase Order",
            amount: "RM 8,500.00",
            status: "Approved",
        },
    ],
    activities: [
        {
            title: "Invoice INV-1001 created",
            time: "10:30 AM",
        },
        {
            title: "Payment received from XYZ Sdn Bhd",
            time: "09:45 AM",
        },
        {
            title: "Purchase Order PO-1008 approved",
            time: "Yesterday",
        },
        {
            title: "New customer ABC Trading added",
            time: "Yesterday",
        },
        {
            title: "Bank reconciliation completed",
            time: "Yesterday",
        },
    ],
};

export default dashboardData;
