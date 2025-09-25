import React, { useState } from "react";
import { useDeleteUserMutation, useGetAllUsersQuery } from "../../services/api";
import { Link } from "react-router-dom";
import AddUserModal from "./AddUserModal";
import EditUserModal from "./EditUserModal";

interface UserDTO {
    id: number;
    username: string;
    email: string;
    role: string;
    isApproved: boolean;
}

const UsersList: React.FC = () => {
    const { data: users = [], isLoading, error, refetch } = useGetAllUsersQuery();
    const [deleteUser] = useDeleteUserMutation();
    const [isAddUserModalOpen, setIsAddUserModalOpen] = useState(false);
    const [isEditUserModalOpen, setIsEditUserModalOpen] = useState(false);
    const [selectedUser, setSelectedUser] = useState<UserDTO | null>(null);



    if (isLoading) return <div className="loading">Loading...</div>;
    if (error) {
        console.error("Error fetching users:", error);
        return <div className="error">Error: {"Failed to load users"}</div>;
    }

    const handleUserAdded = () => {
        refetch(); // Refresh the user list
    };

    const handleUserUpdated = () => {
        refetch();
    };

    const handleCloseEditModal = () => {
        setIsEditUserModalOpen(false);
        setSelectedUser(null);
    };

    const handleEditUser = (user: UserDTO) => {
        setSelectedUser(user);
        setIsEditUserModalOpen(true);
    };

    const handleDeleteUser = async (userId: number, username: string) => {
        if (!window.confirm(`Are you sure you want to delete user "${username}"? This action cannot be undone.`)) {
            return;
        }
        try {
            await deleteUser(userId).unwrap();
            refetch();
            alert(`User "${username}" Deleted`);
        } catch (err: any) {
            alert(`Failed to delete user: ${err.data?.message || err.message}`);
        }
    };

    return (
        <div className="users-list-container">
            <AddUserModal
                isOpen={isAddUserModalOpen}
                onClose={() => setIsAddUserModalOpen(false)}
                onUserAdded={handleUserAdded}
            />
            <EditUserModal
                isOpen={isEditUserModalOpen}
                onClose={handleCloseEditModal}
                onUserUpdated={handleUserUpdated}
                user={selectedUser}
            />

            <div className="Navbar">
                <h1 className="title">Q&A Portal Admin Dashboard</h1>
                <div className="links">
                    <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
                    <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
                    <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
                    <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
                </div>
            </div>
            <div className="navigate">
                <Link to="/dashboard/users" className="nav-link">
                    List of Users
                </Link>
                <Link to="/dashboard/approval" className="nav-link">
                    Approval Requests
                </Link>
                <Link to="/dashboard/roleapproval" className="nav-link">
                    Role Approval Requests
                </Link>

            </div>
            <div className="top">
                <h2 className="section-title">All Users</h2>
                <button
                    className="add-user-btn"
                    onClick={() => setIsAddUserModalOpen(true)}
                >
                    + Add User
                </button>
            </div>
            {users.length === 0 ? (
                <p className="no-data">No users found.</p>
            ) : (
                <div className="user-grid">
                    {users.map((user) => (
                        <div key={user.id} className="user-card">
                            <p className="user-id">ID: {user.id}</p>
                            <p className="user-info">Username: {user.username}</p>
                            <p className="user-info">Email: {user.email}</p>
                            <p className="user-info">Role: {user.role}</p>
                            <div className="user-actions">
                                <button
                                    className="edit-btn"
                                    onClick={() => handleEditUser(user)}
                                >
                                    Edit
                                </button>
                                <button
                                    className="delete-btn"
                                    onClick={() => handleDeleteUser(user.id, user.username)}
                                >
                                    Delete
                                </button>
                            </div>
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
};

export default UsersList;