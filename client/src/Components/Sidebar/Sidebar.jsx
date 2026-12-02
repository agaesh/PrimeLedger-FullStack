import './Sidebar.css';
import { Link } from 'react-router-dom';
import { LogOut, ChevronDown, ChevronRight, X } from 'lucide-react';
import { useState } from 'react'; 
import sidebarItems from './SidebarItems';
import SidebarLogo from './PrimeLedger.png'

function Sidebar({ isOpen, onClose }) {
    // Track which parent is open
    const [activeItem, setActiveItem] = useState(null);

    return (
        <aside
            id="primary-sidebar"
            className={`sidebar${isOpen ? '' : ' sidebar-closed'}`}
            aria-label="Primary navigation"
            aria-hidden={!isOpen}
            inert={!isOpen}
        >
            {/* Logo Area */}
            <div className="sidebar-logo">
                <img src={SidebarLogo} alt="Sidebar Logo" />
                <button
                    type="button"
                    className="sidebar-close-button"
                    aria-label="Close sidebar"
                    aria-controls="primary-sidebar"
                    aria-expanded="true"
                    onClick={onClose}
                >
                    <X size={23} strokeWidth={2.2} />
                </button>
            </div>

            {/* Navigation */}
            <nav className="sidebar-nav">
                {sidebarItems.map((item) => {
                    const Icon = item.icon;
                    const isOpen = activeItem === item.title;

                    return (
                        <div key={item.title}>
                            {item.link ? (
                                <Link to={item.link} className="sidebar-nav-item">
                                    <Icon size={20} strokeWidth={2.2} />
                                    <span>{item.title}</span>
                                </Link>
                            ) : (
                                <>
                                    <div
                                        className={`sidebar-nav-parent ${isOpen ? "active" : ""}`}
                                        onClick={() => setActiveItem(isOpen ? null : item.title)}
                                    >
                                        <Icon size={20} strokeWidth={2.2} />
                                        <span>{item.title}</span>
                                        <div className="sidebar-nav-parent-icon">
                                        {isOpen ? (
                                                    <ChevronDown size={21} strokeWidth={2} />
                                                ) : (
                                                    <ChevronRight size={21} strokeWidth={2} />
                                                )}
                                            </div>
                                    </div>

                                        {isOpen && (
                                            <div className={`sidebar-nav-submenu ${isOpen ? " open" : ""}`}>
                                    {item.children?.map((child) => {
                                        const ChildIcon = child.icon;
                                        return (
                                            <Link
                                                key={child.title}
                                                to={child.link}
                                                className="sidebar-nav-item child"
                                            >
                                                <ChildIcon size={18} strokeWidth={2} />
                                                <span>{child.title}</span>
                                            </Link>
                                        );
                                    })}
                                        </div>
                                    )}
                                </>
                            )}
                        </div>
                    );
                })}

                <button
                    type="button"
                    className="sidebar-nav-item sidebar-logout-button"
                >
                    <LogOut size={20} strokeWidth={2.2} />
                    <span>Log out</span>
                </button>
            </nav>
        </aside>
    );
}

export default Sidebar;