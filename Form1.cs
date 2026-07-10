using FluentFTP;
using Microsoft.Data.SqlClient;
using System.Collections.Concurrent;
using System.Data;
using System.Net;
using System.Security.Cryptography;

namespace IntegraçãoCatalogo
{
    public partial class Form1 : Form
    {
        private static readonly string[] Exts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        public Form1()
        {
            InitializeComponent();

            // se o botão já existe no Designer:
            btnConfig.Click += (s, e) => OpenSettings();
            this.Load += Form1_Load;
            // atalho de teclado: Ctrl+,
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.Oemcomma) { OpenSettings(); e.Handled = true; }
            };
        }

        private void Form1_Load(object sender, EventArgs e) => ApplySettingsToUI();

        // ---- chama o FrmSettings e, ao fechar, recarrega as configs na tela
        private void OpenSettings()
        {
            using (var dlg = new FrmSettings())
            {
                var dr = dlg.ShowDialog(this);
                // se no FrmSettings você setar DialogResult.OK ao salvar, atualiza só quando salvar:
                // if (dr == DialogResult.OK) ApplySettingsToUI();

                // se preferir, recarrega sempre ao fechar:
                ApplySettingsToUI();
            }
        }

        // ---- aplica os valores atuais dos Settings nos controles do Form1
        private void ApplySettingsToUI()
        {
            txtPasta.Text = Properties.Settings.Default.FotosDir ?? string.Empty;

            try
            {
                var csb = new SqlConnectionStringBuilder(Properties.Settings.Default.LocalDb ?? "");
                lblServidor.Text = $"Local: {csb.DataSource} - {csb.InitialCatalog}";
            }
            catch
            {
                lblServidor.Text = "Local: (conexão inválida)";
            }
        }
        // ===========================================================
        // ESTRUTURAS (LOCAL): T_FOTO_ALTER, T_PROD_ALTER
        // ===========================================================
        private void GarantirEstruturasLocais()
        {
            using var cn = Db.Local();

            // ==========================================================
            // T_FOTO_ALTER permanece igual
            // ==========================================================
            Db.ExecNonQuery(cn, @"
        IF OBJECT_ID('dbo.T_FOTO_ALTER','U') IS NULL
        BEGIN
            CREATE TABLE dbo.T_FOTO_ALTER(
                FO_NOME        VARCHAR(260)   NOT NULL,
                FO_LEN         BIGINT         NOT NULL,
                FO_LASTWRITE   DATETIME       NOT NULL,
                FO_DAT_ALTER   DATETIME       NOT NULL DEFAULT(GETDATE()),
                FO_LAST_SENT   DATETIME       NULL,
                FO_HASH        CHAR(64)       NULL,
                CONSTRAINT PK_T_FOTO_ALTER PRIMARY KEY(FO_NOME)
            );
            CREATE INDEX IX_T_FOTO_ALTER_DAT_ALTER ON dbo.T_FOTO_ALTER(FO_DAT_ALTER);
        END
        ELSE
        BEGIN
            IF COL_LENGTH('dbo.T_FOTO_ALTER','FO_LEN')       IS NULL ALTER TABLE dbo.T_FOTO_ALTER ADD FO_LEN BIGINT NULL;
            IF COL_LENGTH('dbo.T_FOTO_ALTER','FO_LASTWRITE') IS NULL ALTER TABLE dbo.T_FOTO_ALTER ADD FO_LASTWRITE DATETIME NULL;
            IF COL_LENGTH('dbo.T_FOTO_ALTER','FO_DAT_ALTER') IS NULL ALTER TABLE dbo.T_FOTO_ALTER ADD FO_DAT_ALTER DATETIME NULL;
            IF COL_LENGTH('dbo.T_FOTO_ALTER','FO_LAST_SENT') IS NULL ALTER TABLE dbo.T_FOTO_ALTER ADD FO_LAST_SENT DATETIME NULL;
            IF COL_LENGTH('dbo.T_FOTO_ALTER','FO_HASH')      IS NULL ALTER TABLE dbo.T_FOTO_ALTER ADD FO_HASH CHAR(64) NULL;

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name='IX_T_FOTO_ALTER_DAT_ALTER'
                  AND object_id=OBJECT_ID('dbo.T_FOTO_ALTER')
            )
                CREATE INDEX IX_T_FOTO_ALTER_DAT_ALTER ON dbo.T_FOTO_ALTER(FO_DAT_ALTER);
        END
    ");

            Db.ExecNonQuery(cn, @"
        IF NOT EXISTS (SELECT 1 FROM sys.types WHERE is_table_type = 1 AND name = 'FotoNomeList')
            CREATE TYPE dbo.FotoNomeList AS TABLE (FO_NOME VARCHAR(260));
    ");

            // ==========================================================
            // T_PROD_ALTER
            // Agora sem SRC_MAX_ALTER
            // ==========================================================
            Db.ExecNonQuery(cn, @"
        IF OBJECT_ID('dbo.T_PROD_ALTER','U') IS NULL
        BEGIN
            CREATE TABLE dbo.T_PROD_ALTER(
                PR_COD    VARCHAR(15) NOT NULL,
                UN_COD    VARCHAR(6)  NOT NULL,
                LAST_SENT DATETIME    NULL,
                CONSTRAINT PK_T_PROD_ALTER PRIMARY KEY(PR_COD, UN_COD)
            );
            CREATE INDEX IX_T_PROD_ALTER_LAST ON dbo.T_PROD_ALTER(LAST_SENT);
        END
        ELSE
        BEGIN
            IF COL_LENGTH('dbo.T_PROD_ALTER','LAST_SENT') IS NULL
                ALTER TABLE dbo.T_PROD_ALTER ADD LAST_SENT DATETIME NULL;

            IF COL_LENGTH('dbo.T_PROD_ALTER','SRC_MAX_ALTER') IS NOT NULL
                ALTER TABLE dbo.T_PROD_ALTER DROP COLUMN SRC_MAX_ALTER;

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name='IX_T_PROD_ALTER_LAST'
                  AND object_id=OBJECT_ID('dbo.T_PROD_ALTER')
            )
                CREATE INDEX IX_T_PROD_ALTER_LAST ON dbo.T_PROD_ALTER(LAST_SENT);
        END
    ");

            // ==========================================================
            // T_GP_ALTER
            // ==========================================================
            Db.ExecNonQuery(cn, @"
        IF OBJECT_ID('dbo.T_GP_ALTER','U') IS NULL
        BEGIN
            CREATE TABLE dbo.T_GP_ALTER(
                GP_COD    VARCHAR(15) NOT NULL,
                LAST_SENT DATETIME    NULL,
                CONSTRAINT PK_T_GP_ALTER PRIMARY KEY(GP_COD)
            );
            CREATE INDEX IX_T_GP_ALTER_LAST ON dbo.T_GP_ALTER(LAST_SENT);
        END
        ELSE
        BEGIN
            IF COL_LENGTH('dbo.T_GP_ALTER','LAST_SENT') IS NULL
                ALTER TABLE dbo.T_GP_ALTER ADD LAST_SENT DATETIME NULL;

            IF COL_LENGTH('dbo.T_GP_ALTER','SRC_MAX_ALTER') IS NOT NULL
                ALTER TABLE dbo.T_GP_ALTER DROP COLUMN SRC_MAX_ALTER;

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name='IX_T_GP_ALTER_LAST'
                  AND object_id=OBJECT_ID('dbo.T_GP_ALTER')
            )
                CREATE INDEX IX_T_GP_ALTER_LAST ON dbo.T_GP_ALTER(LAST_SENT);
        END
    ");

            // ==========================================================
            // T_SP_ALTER
            // ==========================================================
            Db.ExecNonQuery(cn, @"
        IF OBJECT_ID('dbo.T_SP_ALTER','U') IS NULL
        BEGIN
            CREATE TABLE dbo.T_SP_ALTER(
                GP_COD    VARCHAR(15) NOT NULL,
                SP_COD    VARCHAR(3)  NOT NULL,
                LAST_SENT DATETIME    NULL,
                CONSTRAINT PK_T_SP_ALTER PRIMARY KEY(GP_COD, SP_COD)
            );
            CREATE INDEX IX_T_SP_ALTER_LAST ON dbo.T_SP_ALTER(LAST_SENT);
        END
        ELSE
        BEGIN
            IF COL_LENGTH('dbo.T_SP_ALTER','LAST_SENT') IS NULL
                ALTER TABLE dbo.T_SP_ALTER ADD LAST_SENT DATETIME NULL;

            IF COL_LENGTH('dbo.T_SP_ALTER','SRC_MAX_ALTER') IS NOT NULL
                ALTER TABLE dbo.T_SP_ALTER DROP COLUMN SRC_MAX_ALTER;

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name='IX_T_SP_ALTER_LAST'
                  AND object_id=OBJECT_ID('dbo.T_SP_ALTER')
            )
                CREATE INDEX IX_T_SP_ALTER_LAST ON dbo.T_SP_ALTER(LAST_SENT);
        END
    ");

            // ==========================================================
            // T_PGP_ALTER
            // ==========================================================
            Db.ExecNonQuery(cn, @"
        IF OBJECT_ID('dbo.T_PGP_ALTER','U') IS NULL
        BEGIN
            CREATE TABLE dbo.T_PGP_ALTER(
                PR_COD    VARCHAR(15) NOT NULL,
                PG_ITEM   INT         NOT NULL,
                LAST_SENT DATETIME    NULL,
                CONSTRAINT PK_T_PGP_ALTER PRIMARY KEY(PR_COD, PG_ITEM)
            );
            CREATE INDEX IX_T_PGP_ALTER_LAST ON dbo.T_PGP_ALTER(LAST_SENT);
        END
        ELSE
        BEGIN
            IF COL_LENGTH('dbo.T_PGP_ALTER','LAST_SENT') IS NULL
                ALTER TABLE dbo.T_PGP_ALTER ADD LAST_SENT DATETIME NULL;

            IF COL_LENGTH('dbo.T_PGP_ALTER','SRC_MAX_ALTER') IS NOT NULL
                ALTER TABLE dbo.T_PGP_ALTER DROP COLUMN SRC_MAX_ALTER;

            IF NOT EXISTS (
                SELECT 1
                FROM sys.indexes
                WHERE name='IX_T_PGP_ALTER_LAST'
                  AND object_id=OBJECT_ID('dbo.T_PGP_ALTER')
            )
                CREATE INDEX IX_T_PGP_ALTER_LAST ON dbo.T_PGP_ALTER(LAST_SENT);
        END
    ");
        }





        // ===========================================================
        // Utilidades de FTP (1 sessão; paralelo opcional)
        // ===========================================================
        private static FluentFTP.FtpClient NewFtpClient()
        {
            var cfg = new FtpConfig
            {
                EncryptionMode = FtpEncryptionMode.None,
                DataConnectionType = FtpDataConnectionType.AutoPassive
            };
            var cli = new FluentFTP.FtpClient(
                Properties.Settings.Default.FtpHost,
                Properties.Settings.Default.FtpPort,
                cfg, null
            );
            cli.Credentials = new NetworkCredential(
                Properties.Settings.Default.FtpUser,
                Properties.Settings.Default.FtpPass
            );
            return cli;
        }
        private sealed class FtpBatchResult
        {
            public List<string> Sent { get; } = new List<string>();                         // caminhos locais enviados
            public List<(string File, string Error)> Failed { get; } = new List<(string, string)>(); // arquivo + erro
        }

        private FtpBatchResult FtpUploadManySerial(
    IEnumerable<(string Local, string Remote)> files,
    bool overwrite,
    SqlConnection cnToMark,
    Action? tick = null)
        {
            var result = new FtpBatchResult();
            using var client = NewFtpClient();
            client.Connect();

            var mode = overwrite ? FluentFTP.FtpRemoteExists.Overwrite : FluentFTP.FtpRemoteExists.Skip;
            string? lastDir = null;
            var markLater = new List<string>(); // fallback, se algum UPDATE falhar

            // NOVO: cache do listing por diretório remoto
            var dirCache = new Dictionary<string, RemoteDirIndex>(StringComparer.OrdinalIgnoreCase);

            foreach (var (local, remoteRaw) in files)
            {
                var remote = remoteRaw.Replace("\\", "/");
                try
                {
                    var dir = GetRemoteDir(remote);

                    if (!string.IsNullOrWhiteSpace(dir) && dir != lastDir)
                    {
                        client.CreateDirectory(dir, true);
                        lastDir = dir;
                    }

                    // NOVO: antes de enviar, remove duplicados com mesmo nome-base e outra extensão
                    DeleteRemoteDuplicatesByBaseName(client, dirCache, remote);

                    client.UploadFile(local, remote, mode, true, FluentFTP.FtpVerify.None);

                    // Após upload bem-sucedido, atualiza cache do diretório
                    var fileName = Path.GetFileName(remote);
                    if (!dirCache.TryGetValue(dir, out var idx))
                    {
                        idx = LoadRemoteDirIndex(client, dir);
                        dirCache[dir] = idx;
                    }
                    idx.Files.Add(fileName);

                    // sucesso: marca de imediato no banco
                    try { MarkSentNow(cnToMark, local); }
                    catch { markLater.Add(local); } // se falhar, marca em lote ao final

                    result.Sent.Add(local);
                }
                catch (Exception ex)
                {
                    result.Failed.Add((local, ex.Message));
                }
                finally
                {
                    tick?.Invoke();
                }
            }

            client.Disconnect();

            // fallback: se algum UPDATE falhou durante o loop, marca em lote
            if (markLater.Count > 0) MarcarFotosEnviadas(cnToMark, markLater);

            return result;
        }


        // ===========================================================
        // Fotos: snapshot -> merge -> enviar pendentes -> marcar enviados
        // ===========================================================
        private IEnumerable<FileInfo> EnumerarFotos(string root) =>
            Directory.Exists(root)
                ? new DirectoryInfo(root).EnumerateFiles("*.*", SearchOption.TopDirectoryOnly)
                    .Where(f => Exts.Contains(f.Extension.ToLowerInvariant()))
                : Enumerable.Empty<FileInfo>();

        private DataTable BuildFotoSnapshot(IEnumerable<FileInfo> arquivos)
        {
            var dt = new DataTable();
            dt.Columns.Add("FO_NOME", typeof(string));
            dt.Columns.Add("FO_LEN", typeof(long));
            dt.Columns.Add("FO_LASTWRITE", typeof(DateTime));
            foreach (var f in arquivos) dt.Rows.Add(f.Name, f.Length, f.LastWriteTime);
            return dt;
        }

        private void UpsertFotoAlter(SqlConnection cn, DataTable snap)
        {
            // staging
            Db.ExecNonQuery(cn, @"
                IF OBJECT_ID('tempdb..#FOTOS_CUR') IS NOT NULL DROP TABLE #FOTOS_CUR;
                CREATE TABLE #FOTOS_CUR(
                    FO_NOME      VARCHAR(260)  COLLATE DATABASE_DEFAULT,
                    FO_LEN       BIGINT,
                    FO_LASTWRITE DATETIME
                );
                ");
            using (var bulk = new SqlBulkCopy(cn))
            {
                bulk.DestinationTableName = "#FOTOS_CUR";
                bulk.ColumnMappings.Add("FO_NOME", "FO_NOME");
                bulk.ColumnMappings.Add("FO_LEN", "FO_LEN");
                bulk.ColumnMappings.Add("FO_LASTWRITE", "FO_LASTWRITE");
                bulk.WriteToServer(snap);
            }

            // merge (atualiza FO_DAT_ALTER quando muda)
            Db.ExecNonQuery(cn, @"
            MERGE dbo.T_FOTO_ALTER AS T
            USING #FOTOS_CUR AS S
              ON T.FO_NOME = S.FO_NOME COLLATE DATABASE_DEFAULT
            WHEN MATCHED AND (T.FO_LEN <> S.FO_LEN OR T.FO_LASTWRITE <> S.FO_LASTWRITE) THEN
              UPDATE SET
                T.FO_LEN       = S.FO_LEN,
                T.FO_LASTWRITE = S.FO_LASTWRITE,
                T.FO_DAT_ALTER = GETDATE()
            WHEN NOT MATCHED BY TARGET THEN
              INSERT(FO_NOME, FO_LEN, FO_LASTWRITE, FO_DAT_ALTER)
              VALUES (S.FO_NOME, S.FO_LEN, S.FO_LASTWRITE, GETDATE());
            ");
        }
        private void MarcarFotosEnviadas(SqlConnection cn, IEnumerable<string> nomes)
        {
            var dt = new DataTable();
            dt.Columns.Add("FO_NOME", typeof(string));
            foreach (var n in nomes.Where(s => !string.IsNullOrWhiteSpace(s))
                                   .Select(Path.GetFileName)
                                   .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                dt.Rows.Add(n);
            }
            if (dt.Rows.Count == 0) return;

            if (cn.State != ConnectionState.Open) cn.Open();

            using var cmd = new SqlCommand(@"
                UPDATE T SET T.FO_LAST_SENT = GETDATE()
                FROM dbo.T_FOTO_ALTER AS T
                JOIN @N AS N ON N.FO_NOME = T.FO_NOME COLLATE DATABASE_DEFAULT;", cn);

            var p = cmd.Parameters.Add("@N", SqlDbType.Structured);
            p.TypeName = "dbo.FotoNomeList"; // precisa existir (criado em GarantirEstruturasLocais)
            p.Value = dt;

            cmd.ExecuteNonQuery();
        }

        // Marca FO_LAST_SENT = GETDATE() para um único arquivo (pelo nome)
        private static void MarkSentNow(SqlConnection cn, string localPathOrName)
        {
            string nome = Path.GetFileName(localPathOrName);
            using var cmd = new SqlCommand(
                "UPDATE dbo.T_FOTO_ALTER SET FO_LAST_SENT = GETDATE() WHERE FO_NOME = @n COLLATE DATABASE_DEFAULT;",
                cn);
            cmd.Parameters.AddWithValue("@n", nome);
            if (cn.State != ConnectionState.Open) cn.Open();
            cmd.ExecuteNonQuery();
        }
        private void btnEnviarFotos_Click(object? sender, EventArgs e)
        {
            try
            {
                // Garante T_FOTO_ALTER e (opcional) o TVP dbo.FotoNomeList
                GarantirEstruturasLocais();                
                string pasta = Properties.Settings.Default.FotosDir;
                if (string.IsNullOrWhiteSpace(pasta) || !Directory.Exists(pasta))
                {
                    MessageBox.Show("Pasta de fotos inválida nas configurações.");
                    return;
                }

                // Lista de imagens
                var arquivos = EnumerarFotos(pasta).ToList();
                if (arquivos.Count == 0) { MessageBox.Show("Nenhuma foto encontrada."); return; }

                using var cn = Db.Local();

                // ===== FASE 1: snapshot + MERGE (atualiza FO_DAT_ALTER) =====
                if (Controls.ContainsKey("progressBar1"))
                {
                    var pb = (ProgressBar)Controls["progressBar1"];
                    pb.Value = 0; pb.Minimum = 0; pb.Maximum = arquivos.Count;
                }
                if (Controls.ContainsKey("progressBar1"))
                {
                    var pb = (ProgressBar)Controls["progressBar1"];
                    int i = 0; foreach (var _ in arquivos) { if (++i % 20 == 0) { pb.Value = Math.Min(i, pb.Maximum); Application.DoEvents(); } }
                }

                var snap = BuildFotoSnapshot(arquivos); // FO_NOME, FO_LEN, FO_LASTWRITE
                UpsertFotoAlter(cn, snap);

                MessageBox.Show($"Fase 1 concluída: {arquivos.Count} arquivo(s) analisado(s).");

                // ===== FASE 2: pendentes -> FTP (marca FO_LAST_SENT a cada sucesso) =====
                var pendentes = new List<string>();
                using (var cmd = new SqlCommand(@"
                    SELECT FO_NOME
                    FROM dbo.T_FOTO_ALTER
                    WHERE FO_LAST_SENT IS NULL OR FO_DAT_ALTER > FO_LAST_SENT
                    ORDER BY FO_DAT_ALTER ASC;", cn))
                {
                    if (cn.State != ConnectionState.Open) cn.Open();
                    using var dr = cmd.ExecuteReader();
                    while (dr.Read()) pendentes.Add(dr.GetString(0));
                }

                if (Controls.ContainsKey("progressBar1"))
                {
                    var pb = (ProgressBar)Controls["progressBar1"];
                    pb.Value = 0; pb.Minimum = 0; pb.Maximum = pendentes.Count;
                }

                if (pendentes.Count == 0)
                {
                    MessageBox.Show("Nenhuma foto pendente para enviar por FTP.");
                    if (Controls.ContainsKey("progressBar1")) ((ProgressBar)Controls["progressBar1"]).Value = 0;
                    return;
                }

                string remoteBase = (Properties.Settings.Default.FtpRemoteDir ?? "").TrimEnd('/');
                bool overwrite = Properties.Settings.Default.FtpOverwrite;

                var lotes = pendentes
                    .Select(n => (Local: Path.Combine(pasta, n), Remote: $"{remoteBase}/{n}"))
                    .Where(t => File.Exists(t.Local))
                    .ToList();

                Action tick = () => {
                    if (Controls.ContainsKey("progressBar1"))
                    {
                        var pb = (ProgressBar)Controls["progressBar1"];
                        if (pb.Value < pb.Maximum) pb.Value++;
                        Application.DoEvents();
                    }
                };

                // 1 sessão FTP + 1 conexão SQL (marcando no sucesso)
                var res = FtpUploadManySerial(lotes, overwrite, cn, tick);

                // Relatório de falhas (para identificar exatamente quais não subiram)
                if (res.Failed.Count > 0)
                {
                    var sb = new System.Text.StringBuilder();
                    sb.AppendLine("Falhas no envio por FTP (primeiras 10):");
                    foreach (var (file, err) in res.Failed.Take(10))
                        sb.AppendLine($"- {Path.GetFileName(file)} -> {err}");

                    var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                               $"ftp-falhas-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
                    File.WriteAllLines(logPath, res.Failed.Select(f => $"{Path.GetFileName(f.File)}\t{f.Error}"));

                    MessageBox.Show($"{sb}\n\nLog completo salvo em:\n{logPath}",
                                    "Erros de FTP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                MessageBox.Show($"Fase 2 (FTP) concluída.\nSucesso: {res.Sent.Count}\nFalhas: {res.Failed.Count}");

                if (Controls.ContainsKey("progressBar1")) ((ProgressBar)Controls["progressBar1"]).Value = 0;
            }
            catch (Exception ex)
            {
                if (Controls.ContainsKey("progressBar1")) ((ProgressBar)Controls["progressBar1"]).Value = 0;
                MessageBox.Show("Erro ao enviar fotos: " + ex.Message);
            }
        }
        // ===========================================================
        // FTP: dedupe por nome-base (remove outras extensões no servidor)
        // ===========================================================
        private sealed class RemoteDirIndex
        {
            // nome do arquivo remoto (com extensão) -> existe
            public HashSet<string> Files { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        private static string GetRemoteDir(string remoteFullPath)
        {
            // remoteFullPath exemplo: "/imagens/789.png"
            var dir = Path.GetDirectoryName(remoteFullPath)?.Replace("\\", "/") ?? "/";
            if (string.IsNullOrWhiteSpace(dir)) dir = "/";
            return dir;
        }

        private static string CombineRemote(string dir, string fileName)
        {
            dir = (dir ?? "").Replace("\\", "/");
            if (string.IsNullOrWhiteSpace(dir) || dir == ".") dir = "/";
            if (!dir.StartsWith("/")) dir = "/" + dir;
            dir = dir.TrimEnd('/');
            return $"{dir}/{fileName}";
        }

        private static string BaseName(string fileName) => Path.GetFileNameWithoutExtension(fileName);

        // Carrega (uma vez) o índice de arquivos existentes no diretório remoto
        private static RemoteDirIndex LoadRemoteDirIndex(FluentFTP.FtpClient client, string remoteDir)
        {
            var idx = new RemoteDirIndex();
            foreach (var item in client.GetListing(remoteDir))
            {
                if (item.Type == FtpObjectType.File && !string.IsNullOrWhiteSpace(item.Name))
                    idx.Files.Add(item.Name);
            }
            return idx;
        }

        // Remove do servidor "mesmo nome-base" com extensões diferentes da atual
        private void DeleteRemoteDuplicatesByBaseName(
            FluentFTP.FtpClient client,
            Dictionary<string, RemoteDirIndex> dirCache,
            string remoteFullPath)
        {
            var remoteFileName = Path.GetFileName(remoteFullPath);
            var remoteDir = GetRemoteDir(remoteFullPath);

            if (!dirCache.TryGetValue(remoteDir, out var idx))
            {
                // garante diretório e carrega index
                client.CreateDirectory(remoteDir, true);
                idx = LoadRemoteDirIndex(client, remoteDir);
                dirCache[remoteDir] = idx;
            }

            var bn = BaseName(remoteFileName);
            var currentExt = Path.GetExtension(remoteFileName);

            foreach (var ext in Exts)
            {
                if (ext.Equals(currentExt, StringComparison.OrdinalIgnoreCase))
                    continue;

                var otherName = bn + ext;

                // se existe no índice, delete
                if (idx.Files.Contains(otherName))
                {
                    var otherFull = CombineRemote(remoteDir, otherName);

                    // delete no servidor
                    client.DeleteFile(otherFull);

                    // atualiza índice local
                    idx.Files.Remove(otherName);
                }
            }

            // garante que o atual passe a existir (após upload vamos manter coerente)
            // (não adiciona aqui para não "mentir" caso o upload falhe)
        }





        // ===========================================================
        // DELTAS (LOCAL) -> NUVEM: T_GRUPO_PRODUTO / T_SUBGRUPO_PRODUTO / T_PRODUTO_GP
        // ===========================================================
        private void GarantirGpAlter(SqlConnection cnLocal)
        {
            Db.ExecNonQuery(cnLocal, @"
        INSERT INTO dbo.T_GP_ALTER (GP_COD, LAST_SENT)
        SELECT G.GP_COD, NULL
        FROM dbo.T_GRUPO_PRODUTO G
        LEFT JOIN dbo.T_GP_ALTER A
               ON A.GP_COD = G.GP_COD
        WHERE G.GP_COD != dbo.fn_ParâmetroSistema('301')
          AND A.GP_COD IS NULL;
    ");
        }

        private void GarantirSpAlter(SqlConnection cnLocal)
        {
            Db.ExecNonQuery(cnLocal, @"
        INSERT INTO dbo.T_SP_ALTER (GP_COD, SP_COD, LAST_SENT)
        SELECT S.GP_COD, S.SP_COD, NULL
        FROM dbo.T_SUBGRUPO_PRODUTO S
        LEFT JOIN dbo.T_SP_ALTER A
               ON A.GP_COD = S.GP_COD
              AND A.SP_COD = S.SP_COD
        WHERE A.GP_COD IS NULL;
    ");
        }

        private void GarantirPgpAlter(SqlConnection cnLocal)
        {
            Db.ExecNonQuery(cnLocal, @"
        INSERT INTO dbo.T_PGP_ALTER (PR_COD, PG_ITEM, LAST_SENT)
        SELECT P.PR_COD, P.PG_ITEM, NULL
        FROM dbo.T_PRODUTO_GP P
        LEFT JOIN dbo.T_PGP_ALTER A
               ON A.PR_COD = P.PR_COD
              AND A.PG_ITEM = P.PG_ITEM
        WHERE A.PR_COD IS NULL;
    ");
        }

        private void SyncGrupoSubgrupoProdutoGpParaNuvem(SqlConnection cnLocal, SqlConnection cnCloud)
        {
            if (cnLocal.State != ConnectionState.Open) cnLocal.Open();
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            // garante chaves nas tabelas locais de controle
            GarantirGpAlter(cnLocal);
            GarantirSpAlter(cnLocal);
            GarantirPgpAlter(cnLocal);

            // 1) GP pendentes
            var dtGp = new DataTable();
            using (var da = new SqlDataAdapter(new SqlCommand(@"
        SELECT
            G.GP_COD,
            G.[GP_DESCRIÇÃO],
            G.[GP_COMISSÃO],
            G.[GP_CLAS_IMP]
        FROM dbo.T_GRUPO_PRODUTO G
        LEFT JOIN dbo.T_GP_ALTER A
               ON A.GP_COD = G.GP_COD
        WHERE G.GP_COD != dbo.fn_ParâmetroSistema('301')
          AND (
                A.LAST_SENT IS NULL
                OR ISNULL(G.GP_DAT_ALTER, CONVERT(datetime,'2000-01-01',120)) > A.LAST_SENT
              );
    ", cnLocal)))
            {
                da.Fill(dtGp);
            }

            if (dtGp.Rows.Count > 0)
                UpsertGrupoNuvem(cnCloud, cnLocal, dtGp);


            // 2) SP pendentes
            
            var dtSp = new DataTable();
            using (var da = new SqlDataAdapter(new SqlCommand(@"
    SELECT
        S.GP_COD,
        S.SP_COD,
        S.[SP_DESCRIÇÃO],
        S.[SP_COMISSÃO],
        S.[SP_CLAS_IMP],
        S.[SP_IMPRESSORA],
        S.[SP_PERC_MARGEM]
    FROM dbo.T_SUBGRUPO_PRODUTO S
    LEFT JOIN dbo.T_SP_ALTER A
           ON A.GP_COD = S.GP_COD
          AND A.SP_COD = S.SP_COD
    WHERE
        (
            A.LAST_SENT IS NULL
            OR ISNULL(S.SP_DAT_ALTER, CONVERT(datetime,'2000-01-01',120)) > A.LAST_SENT
        )
        AND S.GP_COD != dbo.fn_ParâmetroSistema('301')
        AND EXISTS (
            SELECT 1
            FROM dbo.T_GRUPO_PRODUTO G
            WHERE G.GP_COD = S.GP_COD
              AND G.GP_COD != dbo.fn_ParâmetroSistema('301')
        );
", cnLocal)))
            {
                da.Fill(dtSp);
            }

            if (dtSp.Rows.Count > 0)
                UpsertSubgrupoNuvem(cnCloud, cnLocal, dtSp);

            // 3) PGP pendentes
            
            var dtPgp = new DataTable();
            using (var da = new SqlDataAdapter(new SqlCommand(@"
    SELECT
        X.PR_COD,
        X.PG_ITEM,
        X.GP_COD,
        X.SP_COD
    FROM dbo.T_PRODUTO_GP X
    LEFT JOIN dbo.T_PGP_ALTER A
           ON A.PR_COD  = X.PR_COD
          AND A.PG_ITEM = X.PG_ITEM
    WHERE
        (
            A.LAST_SENT IS NULL
            OR ISNULL(X.PG_DAT_ALTER, CONVERT(datetime,'2000-01-01',120)) > A.LAST_SENT
        )
        AND (
            X.GP_COD IS NULL
            OR (
                X.GP_COD != dbo.fn_ParâmetroSistema('301')
                AND EXISTS (
                    SELECT 1
                    FROM dbo.T_GRUPO_PRODUTO G
                    WHERE G.GP_COD = X.GP_COD
                )
            )
        )
        AND (
            X.SP_COD IS NULL
            OR EXISTS (
                SELECT 1
                FROM dbo.T_SUBGRUPO_PRODUTO S
                WHERE S.GP_COD = X.GP_COD
                  AND S.SP_COD = X.SP_COD
            )
        );
", cnLocal)))
            {
                da.Fill(dtPgp);
            }

            if (dtPgp.Rows.Count > 0)
                UpsertProdutoGpNuvem(cnCloud, cnLocal, dtPgp);
        }
        private void UpsertGrupoNuvem(SqlConnection cnCloud, SqlConnection cnLocal, DataTable envio)
        {
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_GP') IS NOT NULL DROP TABLE #TMP_GP;
        CREATE TABLE #TMP_GP(
            GP_COD         VARCHAR(15) COLLATE DATABASE_DEFAULT,
            [GP_DESCRIÇÃO] VARCHAR(50) COLLATE DATABASE_DEFAULT,
            [GP_COMISSÃO]  DECIMAL(4,2),
            [GP_CLAS_IMP]  INT
        );
    ");

            using (var bulk = new SqlBulkCopy(cnCloud, SqlBulkCopyOptions.CheckConstraints, null))
            {
                bulk.DestinationTableName = "#TMP_GP";
                foreach (DataColumn col in envio.Columns)
                    bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);

                bulk.WriteToServer(envio);
            }

            Db.ExecNonQuery(cnCloud, @"
        MERGE dbo.T_GRUPO_PRODUTO AS T
        USING #TMP_GP AS S
          ON T.GP_COD = S.GP_COD COLLATE DATABASE_DEFAULT
        WHEN MATCHED THEN
          UPDATE SET
            T.[GP_DESCRIÇÃO] = S.[GP_DESCRIÇÃO],
            T.[GP_COMISSÃO]  = S.[GP_COMISSÃO],
            T.[GP_CLAS_IMP]  = S.[GP_CLAS_IMP]
        WHEN NOT MATCHED BY TARGET THEN
          INSERT (GP_COD, [GP_DESCRIÇÃO], [GP_COMISSÃO], [GP_CLAS_IMP])
          VALUES (S.GP_COD, S.[GP_DESCRIÇÃO], S.[GP_COMISSÃO], S.[GP_CLAS_IMP]);
    ");

            if (cnLocal.State != ConnectionState.Open) cnLocal.Open();

            Db.ExecNonQuery(cnLocal, @"
        IF OBJECT_ID('tempdb..#GP_KEYS') IS NOT NULL DROP TABLE #GP_KEYS;
        CREATE TABLE #GP_KEYS(
            GP_COD VARCHAR(15) COLLATE DATABASE_DEFAULT
        );
    ");

            var dtKeys = new DataTable();
            dtKeys.Columns.Add("GP_COD", typeof(string));

            foreach (DataRow r in envio.Rows)
                dtKeys.Rows.Add(Convert.ToString(r["GP_COD"]));

            using (var bulkKeys = new SqlBulkCopy(cnLocal))
            {
                bulkKeys.DestinationTableName = "#GP_KEYS";
                bulkKeys.ColumnMappings.Add("GP_COD", "GP_COD");
                bulkKeys.WriteToServer(dtKeys);
            }

            Db.ExecNonQuery(cnLocal, @"
        UPDATE A
           SET A.LAST_SENT = GETDATE()
        FROM dbo.T_GP_ALTER A
        JOIN #GP_KEYS K
          ON K.GP_COD = A.GP_COD COLLATE DATABASE_DEFAULT;
    ");
        }
        private void UpsertSubgrupoNuvem(SqlConnection cnCloud, SqlConnection cnLocal, DataTable envio)
        {
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_SP') IS NOT NULL DROP TABLE #TMP_SP;
        CREATE TABLE #TMP_SP(
            GP_COD           VARCHAR(15) COLLATE DATABASE_DEFAULT,
            SP_COD           VARCHAR(3)  COLLATE DATABASE_DEFAULT,
            [SP_DESCRIÇÃO]   VARCHAR(50) COLLATE DATABASE_DEFAULT,
            [SP_COMISSÃO]    DECIMAL(4,2),
            [SP_CLAS_IMP]    INT,
            [SP_IMPRESSORA]  VARCHAR(50) COLLATE DATABASE_DEFAULT,
            [SP_PERC_MARGEM] DECIMAL(5,2)
        );
    ");

            using (var bulk = new SqlBulkCopy(cnCloud, SqlBulkCopyOptions.CheckConstraints, null))
            {
                bulk.DestinationTableName = "#TMP_SP";
                bulk.ColumnMappings.Add("GP_COD", "GP_COD");
                bulk.ColumnMappings.Add("SP_COD", "SP_COD");
                bulk.ColumnMappings.Add("SP_DESCRIÇÃO", "SP_DESCRIÇÃO");
                bulk.ColumnMappings.Add("SP_COMISSÃO", "SP_COMISSÃO");
                bulk.ColumnMappings.Add("SP_CLAS_IMP", "SP_CLAS_IMP");
                bulk.ColumnMappings.Add("SP_IMPRESSORA", "SP_IMPRESSORA");
                bulk.ColumnMappings.Add("SP_PERC_MARGEM", "SP_PERC_MARGEM");
                bulk.WriteToServer(envio);
            }

            // Mantém apenas subgrupos cujo grupo pai já exista na nuvem
            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_SP_VALIDO') IS NOT NULL DROP TABLE #TMP_SP_VALIDO;

        SELECT T.*
        INTO #TMP_SP_VALIDO
        FROM #TMP_SP T
        INNER JOIN dbo.T_GRUPO_PRODUTO G
                ON G.GP_COD = T.GP_COD COLLATE DATABASE_DEFAULT;
    ");

            Db.ExecNonQuery(cnCloud, @"
        MERGE dbo.T_SUBGRUPO_PRODUTO AS T
        USING #TMP_SP_VALIDO AS S
          ON  T.GP_COD = S.GP_COD COLLATE DATABASE_DEFAULT
          AND T.SP_COD = S.SP_COD COLLATE DATABASE_DEFAULT
        WHEN MATCHED THEN
          UPDATE SET
            T.[SP_DESCRIÇÃO]   = S.[SP_DESCRIÇÃO],
            T.[SP_COMISSÃO]    = S.[SP_COMISSÃO],
            T.[SP_CLAS_IMP]    = S.[SP_CLAS_IMP],
            T.[SP_IMPRESSORA]  = S.[SP_IMPRESSORA],
            T.[SP_PERC_MARGEM] = S.[SP_PERC_MARGEM]
        WHEN NOT MATCHED BY TARGET THEN
          INSERT(
              GP_COD,
              SP_COD,
              [SP_DESCRIÇÃO],
              [SP_COMISSÃO],
              [SP_CLAS_IMP],
              [SP_IMPRESSORA],
              [SP_PERC_MARGEM]
          )
          VALUES(
              S.GP_COD,
              S.SP_COD,
              S.[SP_DESCRIÇÃO],
              S.[SP_COMISSÃO],
              S.[SP_CLAS_IMP],
              S.[SP_IMPRESSORA],
              S.[SP_PERC_MARGEM]
          );
    ");

            if (cnLocal.State != ConnectionState.Open) cnLocal.Open();

            Db.ExecNonQuery(cnLocal, @"
        IF OBJECT_ID('tempdb..#SP_KEYS') IS NOT NULL DROP TABLE #SP_KEYS;
        CREATE TABLE #SP_KEYS(
            GP_COD VARCHAR(15) COLLATE DATABASE_DEFAULT,
            SP_COD VARCHAR(3)  COLLATE DATABASE_DEFAULT
        );
    ");

            // Marca LAST_SENT só dos subgrupos realmente válidos/enviáveis
            var dtKeys = new DataTable();

            using (var da = new SqlDataAdapter(new SqlCommand(@"
        SELECT GP_COD, SP_COD
        FROM #TMP_SP_VALIDO;
    ", cnCloud)))
            {
                da.Fill(dtKeys);
            }

            using (var bulkKeys = new SqlBulkCopy(cnLocal))
            {
                bulkKeys.DestinationTableName = "#SP_KEYS";
                bulkKeys.ColumnMappings.Add("GP_COD", "GP_COD");
                bulkKeys.ColumnMappings.Add("SP_COD", "SP_COD");
                bulkKeys.WriteToServer(dtKeys);
            }

            Db.ExecNonQuery(cnLocal, @"
        UPDATE A
           SET A.LAST_SENT = GETDATE()
        FROM dbo.T_SP_ALTER A
        JOIN #SP_KEYS K
          ON  K.GP_COD = A.GP_COD COLLATE DATABASE_DEFAULT
          AND K.SP_COD = A.SP_COD COLLATE DATABASE_DEFAULT;
    ");
        }

        private void UpsertProdutoGpNuvem(SqlConnection cnCloud, SqlConnection cnLocal, DataTable envio)
        {
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_PGP') IS NOT NULL DROP TABLE #TMP_PGP;
        CREATE TABLE #TMP_PGP(
            PR_COD VARCHAR(15) COLLATE DATABASE_DEFAULT,
            PG_ITEM INT,
            GP_COD VARCHAR(15) COLLATE DATABASE_DEFAULT,
            SP_COD VARCHAR(3)  COLLATE DATABASE_DEFAULT
        );");

            using (var bulk = new SqlBulkCopy(cnCloud, SqlBulkCopyOptions.CheckConstraints, null))
            {
                bulk.DestinationTableName = "#TMP_PGP";

                bulk.ColumnMappings.Add("PR_COD", "PR_COD");
                bulk.ColumnMappings.Add("PG_ITEM", "PG_ITEM");
                bulk.ColumnMappings.Add("GP_COD", "GP_COD");
                bulk.ColumnMappings.Add("SP_COD", "SP_COD");

                bulk.WriteToServer(envio);
            }

            Db.ExecNonQuery(cnCloud, @"
        MERGE dbo.T_PRODUTO_GP AS T
        USING #TMP_PGP AS S
          ON  T.PR_COD = S.PR_COD COLLATE DATABASE_DEFAULT
          AND T.PG_ITEM = S.PG_ITEM
        WHEN MATCHED THEN
          UPDATE SET
            T.GP_COD = S.GP_COD,
            T.SP_COD = S.SP_COD
        WHEN NOT MATCHED BY TARGET THEN
          INSERT(
              PR_COD,
              PG_ITEM,
              GP_COD,
              SP_COD
          )
          VALUES(
              S.PR_COD,
              S.PG_ITEM,
              S.GP_COD,
              S.SP_COD
          );
    ");

            // marca LAST_SENT no LOCAL com base no que foi enviado
            if (cnLocal.State != ConnectionState.Open) cnLocal.Open();

            Db.ExecNonQuery(cnLocal, @"
        IF OBJECT_ID('tempdb..#PGP_KEYS') IS NOT NULL DROP TABLE #PGP_KEYS;
        CREATE TABLE #PGP_KEYS(
            PR_COD VARCHAR(15) COLLATE DATABASE_DEFAULT,
            PG_ITEM INT
        );
    ");

            var dtKeys = new DataTable();
            dtKeys.Columns.Add("PR_COD", typeof(string));
            dtKeys.Columns.Add("PG_ITEM", typeof(int));

            foreach (DataRow r in envio.Rows)
                dtKeys.Rows.Add(
                    Convert.ToString(r["PR_COD"]),
                    Convert.ToInt32(r["PG_ITEM"])
                );

            using (var bulkKeys = new SqlBulkCopy(cnLocal))
            {
                bulkKeys.DestinationTableName = "#PGP_KEYS";
                bulkKeys.ColumnMappings.Add("PR_COD", "PR_COD");
                bulkKeys.ColumnMappings.Add("PG_ITEM", "PG_ITEM");
                bulkKeys.WriteToServer(dtKeys);
            }

            Db.ExecNonQuery(cnLocal, @"
        UPDATE A
           SET A.LAST_SENT = GETDATE()
        FROM dbo.T_PGP_ALTER A
        JOIN #PGP_KEYS K
          ON  K.PR_COD = A.PR_COD COLLATE DATABASE_DEFAULT
          AND K.PG_ITEM = A.PG_ITEM;
    ");
        }




        // ===========================================================
        // Produtos: snapshot de delta -> pendentes -> MERGE local+nuvem -> marcar enviados
        // ===========================================================


        private void UpsertProdAlter(SqlConnection cn)
        {
            if (cn.State != ConnectionState.Open) cn.Open();

            Db.ExecNonQuery(cn, @"
        MERGE dbo.T_PROD_ALTER AS T
        USING (
            SELECT V.PR_COD, V.UN_COD
            FROM dbo.T_VENDIDO V
        ) AS S
          ON  T.PR_COD = S.PR_COD COLLATE DATABASE_DEFAULT
          AND T.UN_COD = S.UN_COD COLLATE DATABASE_DEFAULT
        WHEN NOT MATCHED BY TARGET THEN
          INSERT(PR_COD, UN_COD)
          VALUES(S.PR_COD, S.UN_COD);
    ");
        }

        private DataTable GetProdutosPendentesParaEnvio(SqlConnection cnLocal)
        {
            var sql = @"
        ;WITH P AS (
            SELECT
                A.PR_COD,
                A.UN_COD
            FROM dbo.T_PROD_ALTER A
            WHERE A.LAST_SENT IS NULL
               OR ISNULL(dbo.fn_DataAlterProduto(A.PR_COD, A.UN_COD), CONVERT(datetime,'2000-01-01',120)) > A.LAST_SENT
        )
        SELECT
            PR.PR_COD,
            VD.UN_COD,

            PR.[PR_DESCRIÇÃO]      AS PR_DESCRICAO,
            PR.PR_SAI_TAB,
            PR.PR_COD_FOR,
            PR.PR_MOD_FOR,
            PR.GP_COD,
            PR.SP_COD,
            EMB_MASTER = dbo.fn_EmbMaster(PR.PR_COD),

            VD.VD_VLR_UNIT,
            VD.VD_COD_BAR,
            VD.VD_VENDIDO,

            PM.PM_DAT_INICIO,
            PM.PM_DAT_FIM,
            PM.IM_VLR_UNIT,

            VD.VD_WEB_EXIBIR,
            VD.VD_WEB_DESTAQUE,
            VD.[VD_WEB_LANÇAMENTO]  AS VD_WEB_LANCAMENTO,
            VD.[VD_WEB_PROMOÇÃO]    AS VD_WEB_PROMOCAO,
            VD.VD_WEB_MAIS_VENDIDO
        FROM P
        JOIN dbo.T_PRODUTO PR
          ON PR.PR_COD = P.PR_COD
        JOIN dbo.T_VENDIDO VD
          ON VD.PR_COD = P.PR_COD
         AND VD.UN_COD = P.UN_COD
        LEFT JOIN dbo.fn_TabUltimaPromoçãoProdutos() PM
          ON PM.PR_COD = VD.PR_COD
         AND PM.UN_COD = VD.UN_COD;
    ";

            var dt = new DataTable();
            using var da = new SqlDataAdapter(new SqlCommand(sql, cnLocal));
            da.Fill(dt);
            return dt;
        }
        private DataTable FiltrarProdutosComFoto(DataTable origem, string pastaFotos)
        {
            if (string.IsNullOrWhiteSpace(pastaFotos) || !Directory.Exists(pastaFotos))
                throw new Exception("Pasta de fotos inválida nas configurações.");

            var nomesArquivo = new HashSet<string>(
                EnumerarFotos(pastaFotos).Select(f => Path.GetFileNameWithoutExtension(f.Name)),
                StringComparer.OrdinalIgnoreCase);

            var linhasValidas = origem.AsEnumerable()
                .Where(r => !r.IsNull("VD_COD_BAR")
                         && nomesArquivo.Contains(Convert.ToString(r["VD_COD_BAR"]) ?? ""))
                .ToList();

            var envio = origem.Clone();
            envio.Rows.Clear();

            foreach (var r in linhasValidas)
                envio.ImportRow(r);

            return envio;
        }
        private void UpsertProdutoSite(SqlConnection cnCloud, DataTable envio)
        {
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_PROD_SITE') IS NOT NULL DROP TABLE #TMP_PROD_SITE;
        CREATE TABLE #TMP_PROD_SITE(
            PR_COD       VARCHAR(15)  COLLATE DATABASE_DEFAULT,
            PR_DESCRICAO VARCHAR(200) COLLATE DATABASE_DEFAULT,
            PR_SAI_TAB   VARCHAR(1)   COLLATE DATABASE_DEFAULT,
            PR_COD_FOR   VARCHAR(70)  COLLATE DATABASE_DEFAULT,
            PR_MOD_FOR   VARCHAR(70)  COLLATE DATABASE_DEFAULT,
            GP_COD       VARCHAR(15)  COLLATE DATABASE_DEFAULT,
            SP_COD       VARCHAR(3)   COLLATE DATABASE_DEFAULT,
            EMB_MASTER   VARCHAR(15)  COLLATE DATABASE_DEFAULT
        );
    ");

            using (var bulk = new SqlBulkCopy(cnCloud, SqlBulkCopyOptions.CheckConstraints, null))
            {
                bulk.DestinationTableName = "#TMP_PROD_SITE";
                bulk.ColumnMappings.Add("PR_COD", "PR_COD");
                bulk.ColumnMappings.Add("PR_DESCRICAO", "PR_DESCRICAO");
                bulk.ColumnMappings.Add("PR_SAI_TAB", "PR_SAI_TAB");
                bulk.ColumnMappings.Add("PR_COD_FOR", "PR_COD_FOR");
                bulk.ColumnMappings.Add("PR_MOD_FOR", "PR_MOD_FOR");
                bulk.ColumnMappings.Add("GP_COD", "GP_COD");
                bulk.ColumnMappings.Add("SP_COD", "SP_COD");
                bulk.ColumnMappings.Add("EMB_MASTER", "EMB_MASTER");
                bulk.WriteToServer(envio);
            }

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#SRC_PROD_SITE') IS NOT NULL DROP TABLE #SRC_PROD_SITE;

        SELECT *
        INTO #SRC_PROD_SITE
        FROM (
            SELECT *,
                   ROW_NUMBER() OVER(
                       PARTITION BY PR_COD
                       ORDER BY PR_COD
                   ) AS rn
            FROM #TMP_PROD_SITE
        ) X
        WHERE rn = 1;
    ");

            Db.ExecNonQuery(cnCloud, @"
        MERGE dbo.T_PRODUTO_SITE AS T
        USING #SRC_PROD_SITE AS S
          ON T.PR_COD = S.PR_COD COLLATE DATABASE_DEFAULT
        WHEN MATCHED THEN
          UPDATE SET
            T.PR_DESCRICAO = S.PR_DESCRICAO,
            T.PR_SAI_TAB   = S.PR_SAI_TAB,
            T.PR_COD_FOR   = S.PR_COD_FOR,
            T.PR_MOD_FOR   = S.PR_MOD_FOR,
            T.GP_COD       = S.GP_COD,
            T.SP_COD       = S.SP_COD,
            T.EMB_MASTER   = S.EMB_MASTER
        WHEN NOT MATCHED BY TARGET THEN
          INSERT(
              PR_COD,
              PR_DESCRICAO,
              PR_SAI_TAB,
              PR_COD_FOR,
              PR_MOD_FOR,
              GP_COD,
              SP_COD,
              EMB_MASTER
          )
          VALUES(
              S.PR_COD,
              S.PR_DESCRICAO,
              S.PR_SAI_TAB,
              S.PR_COD_FOR,
              S.PR_MOD_FOR,
              S.GP_COD,
              S.SP_COD,
              S.EMB_MASTER
          );
    ");
        }

        private void UpsertVendidoSite(SqlConnection cnCloud, DataTable envio)
        {
            if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#TMP_VEND_SITE') IS NOT NULL DROP TABLE #TMP_VEND_SITE;
        CREATE TABLE #TMP_VEND_SITE(
            PR_COD               VARCHAR(15) COLLATE DATABASE_DEFAULT,
            UN_COD               VARCHAR(6)  COLLATE DATABASE_DEFAULT,
            VD_VLR_UNIT          MONEY,
            VD_COD_BAR           VARCHAR(14) COLLATE DATABASE_DEFAULT,
            VD_VENDIDO           CHAR(1)     COLLATE DATABASE_DEFAULT,
            PM_DAT_INICIO        DATETIME,
            PM_DAT_FIM           DATETIME,
            IM_VLR_UNIT          MONEY,
            VD_WEB_EXIBIR        VARCHAR(1)  COLLATE DATABASE_DEFAULT,
            VD_WEB_DESTAQUE      VARCHAR(1)  COLLATE DATABASE_DEFAULT,
            [VD_WEB_LANÇAMENTO]  VARCHAR(1)  COLLATE DATABASE_DEFAULT,
            [VD_WEB_PROMOÇÃO]    VARCHAR(1)  COLLATE DATABASE_DEFAULT,
            VD_WEB_MAIS_VENDIDO  VARCHAR(1)  COLLATE DATABASE_DEFAULT
        );
    ");

            using (var bulk = new SqlBulkCopy(cnCloud, SqlBulkCopyOptions.CheckConstraints, null))
            {
                bulk.DestinationTableName = "#TMP_VEND_SITE";
                bulk.ColumnMappings.Add("PR_COD", "PR_COD");
                bulk.ColumnMappings.Add("UN_COD", "UN_COD");
                bulk.ColumnMappings.Add("VD_VLR_UNIT", "VD_VLR_UNIT");
                bulk.ColumnMappings.Add("VD_COD_BAR", "VD_COD_BAR");
                bulk.ColumnMappings.Add("VD_VENDIDO", "VD_VENDIDO");
                bulk.ColumnMappings.Add("PM_DAT_INICIO", "PM_DAT_INICIO");
                bulk.ColumnMappings.Add("PM_DAT_FIM", "PM_DAT_FIM");
                bulk.ColumnMappings.Add("IM_VLR_UNIT", "IM_VLR_UNIT");
                bulk.ColumnMappings.Add("VD_WEB_EXIBIR", "VD_WEB_EXIBIR");
                bulk.ColumnMappings.Add("VD_WEB_DESTAQUE", "VD_WEB_DESTAQUE");
                bulk.ColumnMappings.Add("VD_WEB_LANCAMENTO", "VD_WEB_LANÇAMENTO");
                bulk.ColumnMappings.Add("VD_WEB_PROMOCAO", "VD_WEB_PROMOÇÃO");
                bulk.ColumnMappings.Add("VD_WEB_MAIS_VENDIDO", "VD_WEB_MAIS_VENDIDO");
                bulk.WriteToServer(envio);
            }

            Db.ExecNonQuery(cnCloud, @"
        IF OBJECT_ID('tempdb..#SRC_VEND_SITE') IS NOT NULL DROP TABLE #SRC_VEND_SITE;

        SELECT *
        INTO #SRC_VEND_SITE
        FROM (
            SELECT *,
                   ROW_NUMBER() OVER(
                       PARTITION BY PR_COD, UN_COD
                       ORDER BY PR_COD, UN_COD
                   ) AS rn
            FROM #TMP_VEND_SITE
        ) X
        WHERE rn = 1;
    ");

            Db.ExecNonQuery(cnCloud, @"
        MERGE dbo.T_VENDIDO_SITE AS T
        USING #SRC_VEND_SITE AS S
          ON  T.PR_COD = S.PR_COD COLLATE DATABASE_DEFAULT
          AND T.UN_COD = S.UN_COD COLLATE DATABASE_DEFAULT
        WHEN MATCHED THEN
          UPDATE SET
            T.VD_VLR_UNIT         = S.VD_VLR_UNIT,
            T.VD_COD_BAR          = S.VD_COD_BAR,
            T.VD_VENDIDO          = S.VD_VENDIDO,
            T.PM_DAT_INICIO       = S.PM_DAT_INICIO,
            T.PM_DAT_FIM          = S.PM_DAT_FIM,
            T.IM_VLR_UNIT         = S.IM_VLR_UNIT,
            T.VD_WEB_EXIBIR       = S.VD_WEB_EXIBIR,
            T.VD_WEB_DESTAQUE     = S.VD_WEB_DESTAQUE,
            T.[VD_WEB_LANÇAMENTO] = S.[VD_WEB_LANÇAMENTO],
            T.[VD_WEB_PROMOÇÃO]   = S.[VD_WEB_PROMOÇÃO],
            T.VD_WEB_MAIS_VENDIDO = S.VD_WEB_MAIS_VENDIDO
        WHEN NOT MATCHED BY TARGET THEN
          INSERT(
              PR_COD,
              UN_COD,
              VD_VLR_UNIT,
              VD_COD_BAR,
              VD_VENDIDO,
              PM_DAT_INICIO,
              PM_DAT_FIM,
              IM_VLR_UNIT,
              VD_WEB_EXIBIR,
              VD_WEB_DESTAQUE,
              [VD_WEB_LANÇAMENTO],
              [VD_WEB_PROMOÇÃO],
              VD_WEB_MAIS_VENDIDO
          )
          VALUES(
              S.PR_COD,
              S.UN_COD,
              S.VD_VLR_UNIT,
              S.VD_COD_BAR,
              S.VD_VENDIDO,
              S.PM_DAT_INICIO,
              S.PM_DAT_FIM,
              S.IM_VLR_UNIT,
              S.VD_WEB_EXIBIR,
              S.VD_WEB_DESTAQUE,
              S.[VD_WEB_LANÇAMENTO],
              S.[VD_WEB_PROMOÇÃO],
              S.VD_WEB_MAIS_VENDIDO
          );
    ");
        }
        private void MarcarLastSentProdutos(SqlConnection cnLocal, DataTable envio)
        {
            if (cnLocal.State != ConnectionState.Open) cnLocal.Open();

            Db.ExecNonQuery(cnLocal, @"
        IF OBJECT_ID('tempdb..#PROD_KEYS') IS NOT NULL DROP TABLE #PROD_KEYS;
        CREATE TABLE #PROD_KEYS(
            PR_COD VARCHAR(15) COLLATE DATABASE_DEFAULT,
            UN_COD VARCHAR(6)  COLLATE DATABASE_DEFAULT
        );
    ");

            var dtKeys = new DataTable();
            dtKeys.Columns.Add("PR_COD", typeof(string));
            dtKeys.Columns.Add("UN_COD", typeof(string));

            foreach (var grp in envio.AsEnumerable()
                                     .GroupBy(r => new
                                     {
                                         PR_COD = Convert.ToString(r["PR_COD"]) ?? "",
                                         UN_COD = Convert.ToString(r["UN_COD"]) ?? ""
                                     }))
            {
                dtKeys.Rows.Add(grp.Key.PR_COD, grp.Key.UN_COD);
            }

            using (var bulk = new SqlBulkCopy(cnLocal))
            {
                bulk.DestinationTableName = "#PROD_KEYS";
                bulk.ColumnMappings.Add("PR_COD", "PR_COD");
                bulk.ColumnMappings.Add("UN_COD", "UN_COD");
                bulk.WriteToServer(dtKeys);
            }

            Db.ExecNonQuery(cnLocal, @"
        UPDATE A
           SET A.LAST_SENT = GETDATE()
        FROM dbo.T_PROD_ALTER A
        JOIN #PROD_KEYS K
          ON  K.PR_COD = A.PR_COD COLLATE DATABASE_DEFAULT
          AND K.UN_COD = A.UN_COD COLLATE DATABASE_DEFAULT;
    ");
        }

        private void btnEnviarProdutos_Click(object? sender, EventArgs e)
        {
            try
            {
                GarantirEstruturasLocais();

                using var cnLocal = Db.Local();
                using var cnCloud = Db.Cloud();

                if (cnLocal.State != ConnectionState.Open) cnLocal.Open();
                if (cnCloud.State != ConnectionState.Open) cnCloud.Open();

                // 1) Primeiro sincroniza Grupo / Subgrupo / Produto_GP
                // porque isso impacta os dados dos produtos no site
                SyncGrupoSubgrupoProdutoGpParaNuvem(cnLocal, cnCloud);

                // 2) Garante que todas as chaves PR_COD + UN_COD existam em T_PROD_ALTER
                UpsertProdAlter(cnLocal);

                // 3) Busca pendentes pela função fn_DataAlterProduto
                var dtPendentes = GetProdutosPendentesParaEnvio(cnLocal);

                if (dtPendentes.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum produto pendente.");
                    return;
                }

                // 4) Filtra apenas quem possui foto
                string pasta = Properties.Settings.Default.FotosDir;
                var envio = FiltrarProdutosComFoto(dtPendentes, pasta);

                if (envio.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum produto pendente possui foto na pasta.");
                    return;
                }

                // 5) Progress bar
                if (Controls.ContainsKey("progressBar1"))
                {
                    var pb = (ProgressBar)Controls["progressBar1"];
                    pb.Minimum = 0;
                    pb.Maximum = envio.Rows.Count;
                    pb.Value = 0;
                }

                // 6) Envia para as duas tabelas novas na nuvem
                UpsertProdutoSite(cnCloud, envio);
                UpsertVendidoSite(cnCloud, envio);

                // 7) Só depois de ambos concluírem, marca LAST_SENT local
                MarcarLastSentProdutos(cnLocal, envio);

                if (Controls.ContainsKey("progressBar1"))
                {
                    var pb = (ProgressBar)Controls["progressBar1"];
                    pb.Value = pb.Maximum;
                    MessageBox.Show($"Produtos enviados/atualizados: {envio.Rows.Count}");
                    pb.Value = 0;
                }
                else
                {
                    MessageBox.Show($"Produtos enviados/atualizados: {envio.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
                if (Controls.ContainsKey("progressBar1"))
                    ((ProgressBar)Controls["progressBar1"]).Value = 0;

                MessageBox.Show("Erro ao enviar produtos: " + ex.Message);
            }
        }




    }
}
