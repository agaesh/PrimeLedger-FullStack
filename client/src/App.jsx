import './App.css'
import Sidebar from './Components/Sidebar/Sidebar'
import { BrowserRouter, Routes, Route } from "react-router-dom";
import Dashboard from './Pages/Dashboard/Dashboards';
import ChartsOfAccounts from './Pages/ChartsOfAccounts/index.jsx';
import { Menu } from 'lucide-react';
import { useState } from 'react';

function App() {
    const [sidebarOpen, setSidebarOpen] = useState(true);

    return (
        <BrowserRouter>
            <div className="app-shell">
                <Sidebar
                    isOpen={sidebarOpen}
                    onClose={() => setSidebarOpen(false)}
                />

                <main className={`app-content${sidebarOpen ? '' : ' sidebar-collapsed'}`}>
                    {!sidebarOpen && (
                        <button
                            type="button"
                            className="sidebar-open-button"
                            aria-label="Open sidebar"
                            aria-controls="primary-sidebar"
                            aria-expanded="false"
                            onClick={() => setSidebarOpen(true)}
                        >
                            <Menu size={24} strokeWidth={2.2} />
                        </button>
                    )}
                    <Routes>
                        <Route path="/" element={<Dashboard/>} />
                        <Route path="/invoice" element={<div>Create Invoice</div>} />
                        <Route path="/documents" element={<div>Documents</div>} />
                        <Route path="/directory" element={<div>Directory</div>} />
                        <Route path="finance/accounts" element={<ChartsOfAccounts/>} /> 
                    </Routes>
                </main>
            </div>
        </BrowserRouter>
    )
}

export default App