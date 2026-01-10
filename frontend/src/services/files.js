import { api } from "../api/api";

export const downloadUserPdf = async (token, userId) => {
    const res = await api.get(`/admin/files/users/${userId}/pdf`, {
        headers: { Authorization: `Bearer ${token}` },
        responseType: "blob",
    });

    return res.data;
};
