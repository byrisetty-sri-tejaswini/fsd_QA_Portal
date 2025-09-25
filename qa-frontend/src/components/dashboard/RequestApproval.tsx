// import React, { useState } from "react";
// import { useNavigate } from "react-router-dom";
// import { useAuth } from "../../hooks/redux";

// const RequestApproval: React.FC = () => {
//   const [message, setMessage] = useState("");
//   const [error, setError] = useState<string | null>(null);
//   const navigate = useNavigate();
//   const { isAuthenticated } = useAuth();
//   const token = localStorage.getItem("token");

//   const handleSubmitRequest = async (e: React.FormEvent) => {
//     e.preventDefault();
//     if (!message.trim()) {
//       setError("Message is required.");
//       return;
//     }

//     try {
//       const response = await fetch("http://localhost:5085/api/user/request-approval", {
//         method: "POST",
//         headers: {
//           Authorization: `Bearer ${token}`,
//           "Content-Type": "application/json",
//         },
//         body: JSON.stringify({ message }),
//       });
//       if (!response.ok) throw new Error("Failed to send approval request");
//       alert("Approval request sent successfully!");
//       navigate("/profile");
//     } catch (err: any) {
//       setError(err.message);
//     }
//   };

//   if (!isAuthenticated) {
//     navigate("/login");
//     return null;
//   }

//   return (
//     <div className="request-approval-container">
//       <div className="request-approval-box">
//         <h2 className="request-title">Request Approval</h2>
//         {error && <p className="error-message">{error}</p>}
//         <form onSubmit={handleSubmitRequest}>
//           <textarea
//             value={message}
//             onChange={(e) => setMessage(e.target.value)}
//             placeholder="Enter your request message..."
//             className="request-textarea"
//           />
//           <button type="submit" className="submit-btn">
//             Send Request
//           </button>
//         </form>
//       </div>
//     </div>
//   );
// };

// export default RequestApproval;