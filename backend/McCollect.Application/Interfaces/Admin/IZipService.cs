namespace McCollect.Aplication.Interfaces.Admin
{
	public interface IZipService
	{
		byte[] CreateZip(Dictionary<string, byte[]> files);
	}
}