import '../Lead.css'

function Lead({lead, changeStatus}){

    const isAccepted = lead.status === "Accepted";

    const { firstName, lastName, suburb, phone, email,  } = lead.customer || {};
    const {id, category, description, price, createdAt, status} = lead

    let formattedDate = "Invalid date";
    if (createdAt) {
      try {
        formattedDate = new Date(createdAt).toLocaleString('en-US', {
          month: 'long',
          day: 'numeric',
          year: 'numeric',
          hour: 'numeric',
          minute: '2-digit',
          hour12: true
        });
        formattedDate = formattedDate
          .replace(',', '')
          .replace(' at ', ' @ ')
          .replace('PM', 'pm')
          .replace('AM', 'am');

      } catch (e) {
        console.error("Error formatting data:", e);
      }
    }

    function addSpaceToCategory(categoryString) {
      if (!categoryString) return "Category";
      return categoryString.replace(/([A-Z])/g, ' $1').trim();
    }

    return (
        <div className='lead-card'>
            <div className="user-info">
                <div className={isAccepted ? "avatar accepted" : "avatar"}>{firstName.charAt(0) || "?"}</div>
                <div className="user-date">
                    {lead.status === "Pending" ? (
                        <h4>{firstName}</h4>
                        ) : (
                        <h4>{firstName} {lastName}</h4>
                        )}
                    <p className="date">{formattedDate}</p>
                </div>
            </div>
            
            <div className="job-details">
                <p className="suburb">
                  <i className="fa-solid fa-location-dot"></i>
                  <span>{suburb}</span>
                </p>
                <p className="job-type">
                  <i className="fa-solid fa-toolbox"></i>
                  <span>{addSpaceToCategory(category)}</span>
                </p>
                <p className="job-id">
                  Job ID: {id}
                </p>
                {isAccepted && <p className="Price"> U$ {(price || 0).toFixed(2)} Lead Invitation</p>}
            </div>

            <div className="job-description">
                <div className='contact'>
                    {isAccepted && (
                      <p>
                        <i className="fa-solid fa-phone"></i>
                        <span className='phone'>{phone}</span>
                      </p>
                    )}
                    {isAccepted && (
                      <p>
                        <i className="fa-solid fa-envelope"></i>
                        <span className= "email">{email}</span>
                      </p>
                    )}
                </div>
                <p className="description">{description}.</p>
            </div>
            {!isAccepted && <div className="job-offer">
                <button  
                 className="Accept"
                 onClick={() => changeStatus(lead.id,'Accepted')}
                 >
                Accept
                </button>
                <button 
                 className="Decline"
                 onClick={() => changeStatus(lead.id,'Rejected')}
                 >
                 Decline
                 </button>
                <p className="Price">
                    <strong>${(price || 0).toFixed(2)}</strong> Lead Invitation
                </p>
            </div>}
        </div>
    )
}

export default Lead