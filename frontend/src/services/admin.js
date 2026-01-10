import { api } from "../api/api";

export const adminUpdateUser = async (token, data) => {
    await api.patch("/admin/update-user", data, {
        headers: { Authorization: `Bearer ${token}` },
    });
};

export const deactivateUsers = async (token, data) => {
    await api.post("/admin/deactivate-users", data, {
        headers: { Authorization: `Bearer ${token}` },
    });
};

export const changePassword = async (token, newPassword, currentPassword) => {
  await api.patch(
    "/admin/change-password",
    { CurrentPassword: currentPassword, NewPassword: newPassword },
    { headers: { Authorization: `Bearer ${token}` } }
  );
};
