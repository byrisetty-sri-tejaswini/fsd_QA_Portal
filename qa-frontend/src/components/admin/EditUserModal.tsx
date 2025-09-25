import React, { useState, useEffect } from 'react';
import { useUpdateUserMutation } from '../../services/api';

interface UserDTO {
    id: number;
    username: string;
    email: string;
    role: string;
    isApproved: boolean;
}

interface EditUserModalProps {
    isOpen: boolean;
    onClose: () => void;
    onUserUpdated: () => void;
    user: UserDTO | null;
}

const EditUserModal: React.FC<EditUserModalProps> = ({ isOpen, onClose, onUserUpdated, user }) => {
    const [updateUser, { isLoading, reset }] = useUpdateUserMutation();
    const [formData, setFormData] = useState({
        username: '',
        email: '',
        role: '',
        isApproved: false
    });
    const [error, setError] = useState('');

    useEffect(() => {
        if (user) {
            const initialFormData = {
                username: user.username,
                email: user.email,
                role: user.role,
                isApproved: user.isApproved
            };
            if (initialFormData.role === 'Admin') {
                initialFormData.isApproved = true;
            };
            setFormData(initialFormData);
        }
        setError('');
        reset();
    }, [user, isOpen, reset]);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        reset();
        if (!user) return;
        console.log(user.id);

        try {
            await updateUser({
                id: user.id,
                userData: formData
            }).unwrap();

            console.log(user.id);
            onUserUpdated();
            onClose();
        } catch (err: any) {
            console.log(user.id);
            setError(err.data?.message || 'Failed to update user');
        }
    };

    const isAdminRole = formData.role === 'Admin';
    const isApprovedDisabled = isAdminRole;

    if (!isOpen || !user) return null;

    return (
        <div className="modal-overlay">
            <div className="modal-content">
                <h2>Edit User</h2>
                {error && <div className="error-message">{error}</div>}
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Username:</label>
                        <input
                            type="text"
                            value={formData.username}
                            onChange={(e) => setFormData({ ...formData, username: e.target.value })}
                            required
                        />
                    </div>
                    <div className="form-group">
                        <label>Email:</label>
                        <input
                            type="email"
                            value={formData.email}
                            onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                            required
                        />
                    </div>
                    <div className="form-group">
                        <label>Role:</label>
                        <select
                            value={formData.role}
                            onChange={(e) => {
                                const newRole = e.target.value;
                                setFormData({
                                    ...formData,
                                    role: newRole,
                                    isApproved: newRole === 'Admin' ? true : formData.isApproved
                                });
                            }
                            }
                            required
                        >
                            <option value="Default">User</option>
                            <option value="Admin">Admin</option>
                        </select>
                    </div>
                    <div className="form-group">
                        <label>
                            <input
                                type="checkbox"
                                checked={formData.isApproved}
                                onChange={(e) => {
                                    if (!isAdminRole) {
                                        setFormData({ ...formData, isApproved: e.target.checked });
                                    }
                                }}
                                disabled={isApprovedDisabled}
                            />
                            {isApprovedDisabled ? 'Approved (Admins are always approved)' : 'Approved'}                        </label>
                    </div>
                    <div className="modal-buttons">
                        <button type="button" onClick={onClose} disabled={isLoading}>
                            Cancel
                        </button>
                        <button type="submit" disabled={isLoading}>
                            {isLoading ? 'Updating...' : 'Update User'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default EditUserModal;