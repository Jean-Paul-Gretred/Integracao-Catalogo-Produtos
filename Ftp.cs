using FluentFTP;
using System.IO;
using System.Net;
namespace IntegraçãoCatalogo
{
    public static class FtpUtil
    {
        public static void Upload(string localPath, string remotePath)
        {
            var cfg = new FtpConfig
            {
                EncryptionMode = FtpEncryptionMode.None,       // FTP puro (porta 21)
                DataConnectionType = FtpDataConnectionType.AutoPassive
            };

            using var client = new FtpClient(
                Properties.Settings.Default.FtpHost,
                Properties.Settings.Default.FtpPort,
                cfg, null
            );

            client.Credentials = new NetworkCredential(
                Properties.Settings.Default.FtpUser,
                Properties.Settings.Default.FtpPass
            );

            client.Connect();

            // Garante pasta remota
            string remoteDir = Path.GetDirectoryName(remotePath)?.Replace("\\", "/") ?? "/";
            if (!string.IsNullOrWhiteSpace(remoteDir))
                client.CreateDirectory(remoteDir, true);

            // Sobe o arquivo (sobrescrevendo, criando pasta se precisar, e verificando)
            client.UploadFile(
                localPath,
                remotePath.Replace("\\", "/"),
                FtpRemoteExists.Overwrite,
                true,
                FtpVerify.Retry
            );

            client.Disconnect();
        }
    }
}
