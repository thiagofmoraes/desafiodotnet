import React, { useState, useEffect } from "react";
import './App.css';
import Lead from './components/Lead.js';

function App() {

  const [tabType, setTabType] = useState("Pending");
  const [leadList, setLeadList] = useState([]);

  useEffect(() => {
    const baseUrl = process.env.REACT_APP_API_BASE_URL;
    fetch(`${baseUrl}/api/leads`)
      .then((res) => res.text())
      .then((data) => {
        console.log(data);
        try {
          const json = JSON.parse(data);
          setLeadList(json);
          console.log(json)
        } catch (err) {
          console.error("Error converting JSON:", err);
        }
      });
  }, []);


  const leadsToShow = leadList.filter(lead => lead.status === tabType);

  function tabChangeOnClick(tab) {
    setTabType(tab);
  }

  function changeStatus(leadId, newStatus) {
      const baseUrl = process.env.REACT_APP_API_BASE_URL;
      fetch(`${baseUrl}/api/leads/${leadId}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ status: newStatus }),
    })
      .then(res => res.json())
      .then(updatedLead => {
        setLeadList(prev =>
          prev.map(lead => lead.id === updatedLead.id ? updatedLead : lead)
        );
      })
      .catch(err => console.error(err));
  }

  return (
    <>
      <div className="root">
        <header className="header">
          <h1>LeadManager SPA</h1>
        </header>

        <main className="main-content">
          <div className="centered-content">
            <div className="tab-container">
              <button
                className={tabType === 'Pending' ? 'tab-button active' : 'tab-button'}
                onClick={() => tabChangeOnClick('Pending')}
              >
                Invited
              </button>
              <button
                className={tabType === 'Accepted' ? 'tab-button active' : 'tab-button'}
                onClick={() => tabChangeOnClick('Accepted')}
              >
                Accepted
              </button>
            </div>
                {leadsToShow.map((lead) => (
                <Lead key = {lead.id} lead={lead} changeStatus = {changeStatus}/>
              ))}
            
          </div>
        </main>

        <footer className="footer">
          <p>Footer</p>
        </footer>
      </div>
    </>
  );
}

export default App;