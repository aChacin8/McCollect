import { downloadUserPdf } from "../services/files.js";
import { useAuth } from "../context/AuthContext.jsx";

export default function DownloadPdfButton() {
  const { token } = useAuth();

  const download = async () => {
    const userId = prompt("Enter User ID");
    if (!userId) return;

    const blob = await downloadUserPdf(token, userId);

    const url = window.URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = "user.pdf";
    a.click();
  };

  return (
    <button className="btn btn-secondary mt-3" onClick={download}>
      Download User PDF
    </button>
  );
}
