import "./DashboardHeader.css";
import { ChevronDown, Info, LogOut } from "lucide-react";
import { useEffect, useRef, useState } from "react";

function DashboardHeader() {
    const [accountMenuOpen, setAccountMenuOpen] = useState(false);
    const [avatarFailed, setAvatarFailed] = useState(false);
    const accountMenuRef = useRef(null);
    const accountButtonRef = useRef(null);

    useEffect(() => {
        if (!accountMenuOpen) {
            return undefined;
        }

        const handlePointerDown = (event) => {
            if (!accountMenuRef.current?.contains(event.target)) {
                setAccountMenuOpen(false);
            }
        };

        const handleKeyDown = (event) => {
            if (event.key === "Escape") {
                setAccountMenuOpen(false);
                accountButtonRef.current?.focus();
            }
        };

        document.addEventListener("pointerdown", handlePointerDown);
        document.addEventListener("keydown", handleKeyDown);

        return () => {
            document.removeEventListener("pointerdown", handlePointerDown);
            document.removeEventListener("keydown", handleKeyDown);
        };
    }, [accountMenuOpen]);

    return (
        <header className="dashboard-header">
            <div className="dashboard-header-copy">
                <h1>Dashboard</h1>
                <p>Welcome back! Here's an overview of your business.</p>
            </div>
            <div
                className="dashboard-account"
                ref={accountMenuRef}
                onBlur={(event) => {
                    if (!event.currentTarget.contains(event.relatedTarget)) {
                        setAccountMenuOpen(false);
                    }
                }}
            >
                <button
                    ref={accountButtonRef}
                    type="button"
                    className="dashboard-account-trigger"
                    aria-label="Account menu for Alex Doe"
                    aria-expanded={accountMenuOpen}
                    aria-controls="dashboard-account-menu"
                    onClick={() => setAccountMenuOpen((isOpen) => !isOpen)}
                >
                    <span className="dashboard-account-avatar">
                        {!avatarFailed ? (
                            <img
                                src="https://ui-avatars.com/api/?name=Alex+Doe&background=f3f4f6&color=111827"
                                alt=""
                                onError={() => setAvatarFailed(true)}
                            />
                        ) : (
                            <span aria-hidden="true">AD</span>
                        )}
                    </span>
                    <span className="dashboard-account-identity">
                        <strong>Alex Doe</strong>
                        <span>Finance Admin</span>
                    </span>
                    <ChevronDown size={16} aria-hidden="true" className={accountMenuOpen ? "is-open" : ""} />
                </button>

                {accountMenuOpen && (
                    <div
                        id="dashboard-account-menu"
                        className="dashboard-account-menu"
                    >
                        <div className="dashboard-account-menu-profile">
                            <span className="dashboard-account-avatar dashboard-account-menu-avatar">
                                {!avatarFailed ? (
                                    <img
                                        src="https://ui-avatars.com/api/?name=Alex+Doe&background=f3f4f6&color=111827"
                                        alt=""
                                        onError={() => setAvatarFailed(true)}
                                    />
                                ) : (
                                    <span aria-hidden="true">AD</span>
                                )}
                            </span>
                            <span className="dashboard-account-menu-identity">
                                <strong>Alex Doe</strong>
                                <span>Finance Admin</span>
                            </span>
                        </div>
                        <div className="dashboard-account-menu-divider" />
                        <button
                            type="button"
                            className="dashboard-account-logout"
                            disabled
                            aria-describedby="signout-unavailable-note"
                        >
                            <LogOut size={18} aria-hidden="true" />
                            <span>Log out</span>
                        </button>
                        <div
                            id="signout-unavailable-note"
                            className="dashboard-account-menu-note"
                            role="note"
                        >
                            <Info size={15} aria-hidden="true" />
                            <span>Sign-out will be available when authentication is connected.</span>
                        </div>
                    </div>
                )}
            </div>
        </header>
    );
}

export default DashboardHeader;
