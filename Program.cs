using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using System.Drawing.Drawing2D;

namespace ValumeCreatif
{
    sealed class LogoMark : Control
    {
        public LogoMark() { Size = new Size(52,52); SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
            var box=new Rectangle(2,2,48,48); using(var path=new GraphicsPath()) { path.AddArc(box.X,box.Y,14,14,180,90); path.AddArc(box.Right-14,box.Y,14,14,270,90); path.AddArc(box.Right-14,box.Bottom-14,14,14,0,90); path.AddArc(box.X,box.Bottom-14,14,14,90,90); path.CloseFigure(); using(var b=new LinearGradientBrush(box,Color.FromArgb(79,132,255),Color.FromArgb(52,208,188),35F)) g.FillPath(b,path); }
            using(var p=new Pen(Color.White,5F)){p.StartCap=LineCap.Round;p.EndCap=LineCap.Round;g.DrawArc(p,12,12,27,27,42,278);}
            using(var b=new SolidBrush(Color.FromArgb(232,255,249))) g.FillPolygon(b,new PointF[]{new PointF(34,8),new PointF(36,15),new PointF(43,17),new PointF(36,19),new PointF(34,26),new PointF(32,19),new PointF(25,17),new PointF(32,15)});
        }
    }
    sealed class FileRow { public string Path, Category, Reason; public long Bytes; public DateTime Modified; public bool Safe; }

    sealed class MainForm : Form
    {
        readonly ListView list = new ListView();
        readonly Label summary = new Label(), status = new Label(), subtitle = new Label();
        readonly ProgressBar progress = new ProgressBar();
        readonly Button scan = new Button(), clean = new Button(), insights = new Button();
        readonly ComboBox filter = new ComboBox(), language = new ComboBox();
        readonly List<FileRow> data = new List<FileRow>();
        string root; bool scanning, changingLanguage;

        // Languages: Turkish, English, Spanish, French, German, Simplified Chinese, Japanese.
        readonly string[][] words = new string[][] {
            new string[] { "Türkçe", "DİSK ALANI İNCELEMESİ · by okankrkc", "Klasör seç ve tara", "Seçilen güvenli adayları Geri Dönüşüm Kutusu'na taşı", "Proje istatistikleri ↗", "Tüm sonuçlar", "Güvenli adaylar", "İncele", "Sistem / korunan", "KATEGORİ", "BOYUT", "DEĞİŞTİRİLME", "DOSYA KONUMU", "Bir klasör veya sürücü seçin. Tarama adları, boyutları ve tarihleri listeler; dosya içeriklerini açmaz.", "Yerel tarama · Bireysel kullanım ücretsiz · Kurumsal lisans ücretli · LinkedIn: linkedin.com/in/okankarakoc", "İncelenecek klasörü veya sürücüyü seçin.", "Taranıyor… erişilemeyen klasörler atlanıyor.", "{0:N0} dosya · {1} toplam · en büyük dosyalar üstte", "Tarama tamamlandı · {0} erişim hatası / atlanan klasör · Dosya içerikleri okunmadı.", "Güvenli aday", "İncele", "Geçici/cache konumunda ve 7 günden eski; bazı uygulamalar yeniden oluşturabilir.", "Geçici/cache dosyası; yakın zamanda kullanılmış olabilir.", "Kişisel dosya olabilir; silmeden önce doğrulayın.", "Windows veya kurulu uygulama alanı; temizleme adayı yapılmaz.", "{0} eski geçici/cache dosyası ({1}) Geri Dönüşüm Kutusu'na taşınacak.\n\nİlk dosya: {2}\n\nDevam edilsin mi?", "Temizliği gözden geçir", "Geri Dönüşüm Kutusu'na taşınan: {0}\nBaşarısız: {1}", "İşlem tamamlandı", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" },
            new string[] { "English", "DISK SPACE REVIEW · by okankrkc", "Choose folder and scan", "Move selected safe candidates to Recycle Bin", "Project insights ↗", "All results", "Safe candidates", "Review", "System / protected", "CATEGORY", "SIZE", "MODIFIED", "FILE LOCATION", "Choose a folder or drive. The scan lists names, sizes, and dates; it does not open file contents.", "Local scan · Free for individuals · Paid business license · LinkedIn: linkedin.com/in/okankarakoc", "Choose a folder or drive to inspect.", "Scanning… inaccessible folders are skipped.", "{0:N0} files · {1} total · largest files first", "Scan complete · {0} access errors / skipped folders · File contents were not read.", "Safe candidate", "Review", "Temporary/cache location and older than 7 days; some apps may recreate it.", "Temporary/cache file; it may have been used recently.", "Could be a personal file; verify before removal.", "Windows or installed application location; excluded from cleanup candidates.", "{0} old temporary/cache files ({1}) will be moved to the Recycle Bin.\n\nFirst file: {2}\n\nContinue?", "Review cleanup", "Moved to Recycle Bin: {0}\nFailed: {1}", "Completed", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" },
            new string[] { "Español", "REVISIÓN DEL ESPACIO EN DISCO · by okankrkc", "Elegir carpeta y analizar", "Mover los candidatos seguros seleccionados a la Papelera", "Estadísticas del proyecto ↗", "Todos los resultados", "Candidatos seguros", "Revisar", "Sistema / protegido", "CATEGORÍA", "TAMAÑO", "MODIFICADO", "UBICACIÓN DEL ARCHIVO", "Elige una carpeta o unidad. El análisis muestra nombres, tamaños y fechas; no abre el contenido de los archivos.", "Análisis local · Gratis para particulares · Licencia comercial de pago · LinkedIn: linkedin.com/in/okankarakoc", "Elige una carpeta o unidad para revisar.", "Analizando… se omiten las carpetas inaccesibles.", "{0:N0} archivos · {1} en total · primero los más grandes", "Análisis completo · {0} errores de acceso / carpetas omitidas · No se leyó el contenido.", "Candidato seguro", "Revisar", "Ubicación temporal/caché y con más de 7 días; algunas aplicaciones pueden recrearlo.", "Archivo temporal/de caché; puede haberse usado recientemente.", "Podría ser un archivo personal; compruébalo antes de eliminarlo.", "Ubicación de Windows o de una aplicación instalada; excluida de la limpieza.", "Se moverán {0} archivos temporales/de caché antiguos ({1}) a la Papelera.\n\nPrimer archivo: {2}\n\n¿Continuar?", "Revisar limpieza", "Movidos a la Papelera: {0}\nError: {1}", "Completado", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" },
            new string[] { "Français", "ANALYSE DE L'ESPACE DISQUE · by okankrkc", "Choisir un dossier et analyser", "Déplacer les éléments sûrs sélectionnés vers la Corbeille", "Statistiques du projet ↗", "Tous les résultats", "Éléments sûrs", "À vérifier", "Système / protégé", "CATÉGORIE", "TAILLE", "MODIFIÉ", "EMPLACEMENT DU FICHIER", "Choisissez un dossier ou un lecteur. L'analyse affiche les noms, tailles et dates sans ouvrir le contenu des fichiers.", "Analyse locale · Gratuit pour les particuliers · Licence professionnelle payante · LinkedIn: linkedin.com/in/okankarakoc", "Choisissez un dossier ou un lecteur à examiner.", "Analyse en cours… les dossiers inaccessibles sont ignorés.", "{0:N0} fichiers · {1} au total · les plus volumineux en premier", "Analyse terminée · {0} erreurs d'accès / dossiers ignorés · Le contenu des fichiers n'a pas été lu.", "Élément sûr", "À vérifier", "Emplacement temporaire/cache et âgé de plus de 7 jours ; certaines applications peuvent le recréer.", "Fichier temporaire/cache, peut-être utilisé récemment.", "Il peut s'agir d'un fichier personnel ; vérifiez avant de le supprimer.", "Emplacement Windows ou d'une application installée ; exclu du nettoyage.", "{0} anciens fichiers temporaires/cache ({1}) seront déplacés vers la Corbeille.\n\nPremier fichier : {2}\n\nContinuer ?", "Vérifier le nettoyage", "Déplacés vers la Corbeille : {0}\nÉchecs : {1}", "Terminé", "o", "Ko", "Mo", "Go", "To", "Katharsis Cleaner" },
            new string[] { "Deutsch", "ÜBERSICHT DES SPEICHERPLATZES · by okankrkc", "Ordner wählen und scannen", "Ausgewählte sichere Kandidaten in den Papierkorb verschieben", "Projektstatistiken ↗", "Alle Ergebnisse", "Sichere Kandidaten", "Prüfen", "System / geschützt", "KATEGORIE", "GRÖSSE", "GEÄNDERT", "DATEIPFAD", "Wähle einen Ordner oder ein Laufwerk. Der Scan listet Namen, Größen und Daten auf, öffnet aber keine Dateiinhalte.", "Lokaler Scan · Kostenlos für Privatpersonen · Kostenpflichtige Unternehmenslizenz · LinkedIn: linkedin.com/in/okankarakoc", "Wähle einen Ordner oder ein Laufwerk zur Prüfung.", "Scan läuft… nicht zugängliche Ordner werden übersprungen.", "{0:N0} Dateien · insgesamt {1} · größte Dateien zuerst", "Scan abgeschlossen · {0} Zugriffsfehler / übersprungene Ordner · Dateiinhalte wurden nicht gelesen.", "Sicherer Kandidat", "Prüfen", "Temporärer Cache-Ordner und älter als 7 Tage; manche Apps können die Datei neu erstellen.", "Temporäre Cache-Datei; sie wurde möglicherweise kürzlich verwendet.", "Könnte eine persönliche Datei sein; vor dem Entfernen prüfen.", "Windows- oder installierter Anwendungsordner; von der Bereinigung ausgeschlossen.", "{0} alte temporäre Cache-Dateien ({1}) werden in den Papierkorb verschoben.\n\nErste Datei: {2}\n\nFortfahren?", "Bereinigung prüfen", "In den Papierkorb verschoben: {0}\nFehlgeschlagen: {1}", "Abgeschlossen", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" },
            new string[] { "简体中文", "磁盘空间检查 · by okankrkc", "选择文件夹并扫描", "将选中的安全候选项移至回收站", "项目统计 ↗", "所有结果", "安全候选项", "需检查", "系统 / 受保护", "类别", "大小", "修改时间", "文件位置", "选择文件夹或驱动器。扫描会列出名称、大小和日期，不会打开文件内容。", "本地扫描 · 个人免费 · 企业许可付费 · LinkedIn: linkedin.com/in/okankarakoc", "选择要检查的文件夹或驱动器。", "正在扫描…跳过无法访问的文件夹。", "{0:N0} 个文件 · 总计 {1} · 按文件大小降序", "扫描完成 · {0} 个访问错误 / 已跳过文件夹 · 未读取文件内容。", "安全候选项", "需检查", "位于临时文件/缓存目录且超过 7 天；部分应用可能会重新生成。", "临时文件/缓存文件，可能最近仍在使用。", "可能是个人文件；删除前请确认。", "Windows 或已安装应用目录；不会作为清理候选项。", "将有 {0} 个旧临时文件/缓存文件（{1}）移至回收站。\n\n首个文件：{2}\n\n是否继续？", "确认清理", "已移至回收站：{0}\n失败：{1}", "已完成", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" },
            new string[] { "日本語", "ディスク容量の確認 · by okankrkc", "フォルダーを選択してスキャン", "選択した安全な候補をごみ箱に移動", "プロジェクト統計 ↗", "すべての結果", "安全な候補", "要確認", "システム / 保護対象", "カテゴリ", "サイズ", "更新日時", "ファイルの場所", "確認するフォルダーまたはドライブを選択してください。スキャンでは名前、サイズ、日時を一覧表示し、ファイルの内容は開きません。", "ローカルスキャン · 個人利用は無料 · 法人ライセンスは有料 · LinkedIn: linkedin.com/in/okankarakoc", "確認するフォルダーまたはドライブを選択してください。", "スキャン中…アクセスできないフォルダーはスキップします。", "{0:N0} 件 · 合計 {1} · 大きいファイル順", "スキャン完了 · アクセスエラー / スキップしたフォルダー {0} 件 · ファイルの内容は読み取っていません。", "安全な候補", "要確認", "一時 / キャッシュの場所にあり、7 日より古いファイルです。一部のアプリは再作成できます。", "一時 / キャッシュファイルです。最近使われた可能性があります。", "個人ファイルの可能性があります。削除前に確認してください。", "Windows またはインストール済みアプリの場所のため、削除候補から除外します。", "古い一時 / キャッシュファイル {0} 件（{1}）をごみ箱に移動します。\n\n先頭のファイル: {2}\n\n続行しますか？", "削除内容の確認", "ごみ箱に移動: {0}\n失敗: {1}", "完了", "B", "KB", "MB", "GB", "TB", "Katharsis Cleaner" }
        };

        int L { get { return language.SelectedIndex < 0 ? 0 : language.SelectedIndex; } }
        string T(int i) { return words[L][i]; }
        public MainForm()
        {
            Text = "Katharsis Cleaner"; MinimumSize = new Size(920, 620); Size = new Size(1180, 760);
            StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(18,22,30); ForeColor = Color.FromArgb(231,236,244); Font = new Font("Segoe UI",9F);
            language.DropDownStyle = ComboBoxStyle.DropDownList; language.Items.AddRange(words.Select(x => x[0]).ToArray()); language.SelectedIndex = 0; language.SelectedIndexChanged += (s,e)=>ApplyLanguage();
            BuildUi(); ApplyLanguage();
        }
        void BuildUi()
        {
            var shell = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=4, Padding=new Padding(22), BackColor=BackColor };
            shell.RowStyles.Add(new RowStyle(SizeType.Absolute,72)); shell.RowStyles.Add(new RowStyle(SizeType.Absolute,72)); shell.RowStyles.Add(new RowStyle(SizeType.Percent,100)); shell.RowStyles.Add(new RowStyle(SizeType.Absolute,36)); Controls.Add(shell);
            var head = new Panel { Dock=DockStyle.Fill };
            head.Controls.Add(new LogoMark { Location=new Point(0,6) });
            head.Controls.Add(new Label { Text="Katharsis Cleaner", Font=new Font("Segoe UI Semibold",22F), ForeColor=Color.White, AutoSize=true, Location=new Point(66,0) });
            subtitle.Text=""; subtitle.Font=new Font("Segoe UI",9F); subtitle.ForeColor=Color.FromArgb(145,161,184); subtitle.AutoSize=true; subtitle.Location=new Point(68,42); head.Controls.Add(subtitle); shell.Controls.Add(head,0,0);
            var bar = new Panel { Dock=DockStyle.Fill, BackColor=Color.FromArgb(27,33,44) };
            SetupButton(scan,"",true); scan.SetBounds(12,16,165,38); scan.Click += async (s,e)=>await ChooseAndScan();
            SetupButton(clean,"",false); clean.SetBounds(185,16,302,38); clean.Enabled=false; clean.Click += (s,e)=>CleanSelected();
            SetupButton(insights,"",false); insights.SetBounds(690,16,170,38); insights.Click+=(s,e)=>Process.Start("https://okankrkc.github.io/Valume-Creatif/");
            filter.DropDownStyle=ComboBoxStyle.DropDownList; filter.Items.AddRange(new object[4]); filter.SetBounds(500,19,180,32); filter.SelectedIndex=0; filter.SelectedIndexChanged+=(s,e)=>Render();
            language.SetBounds(872,19,145,32); bar.Controls.Add(scan); bar.Controls.Add(clean); bar.Controls.Add(filter); bar.Controls.Add(insights); bar.Controls.Add(language); shell.Controls.Add(bar,0,1);
            var area = new Panel { Dock=DockStyle.Fill, Padding=new Padding(0,12,0,0) };
            summary.ForeColor=Color.FromArgb(190,202,219); summary.Dock=DockStyle.Top; summary.Height=34; summary.TextAlign=ContentAlignment.MiddleLeft;
            list.Dock=DockStyle.Fill; list.View=View.Details; list.FullRowSelect=true; list.CheckBoxes=true; list.HideSelection=false; list.BackColor=Color.FromArgb(24,29,39); list.ForeColor=Color.FromArgb(225,232,242); list.BorderStyle=BorderStyle.None;
            for(int i=0;i<4;i++)list.Columns.Add("",new int[]{150,100,155,650}[i]);
            list.ItemChecked+=(s,e)=>{ if(!scanning && e.Item.Checked && e.Item.Tag is FileRow && !((FileRow)e.Item.Tag).Safe) e.Item.Checked=false; UpdateClean(); };
            progress.Dock=DockStyle.Bottom; progress.Height=5; progress.Style=ProgressBarStyle.Marquee; progress.Visible=false;
            area.Controls.Add(list); area.Controls.Add(summary); area.Controls.Add(progress); shell.Controls.Add(area,0,2);
            status.ForeColor=Color.FromArgb(137,151,173); status.Dock=DockStyle.Fill; status.TextAlign=ContentAlignment.MiddleLeft; shell.Controls.Add(status,0,3);
        }
        void ApplyLanguage()
        {
            if(language.SelectedIndex<0)return; changingLanguage=true;
            subtitle.Text="Valume Creatif · " + T(1); scan.Text=T(2); clean.Text=T(3); insights.Text=T(4);
            filter.Items.Clear(); filter.Items.AddRange(new object[]{T(5),T(6),T(7),T(8)}); filter.SelectedIndex=0;
            list.Columns[0].Text=T(9); list.Columns[1].Text=T(10); list.Columns[2].Text=T(11); list.Columns[3].Text=T(12);
            if(data.Count==0)summary.Text=T(13); status.Text=T(14); changingLanguage=false; Render();
        }
        void SetupButton(Button b,string text,bool primary){ b.Text=text; b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0; b.BackColor=primary?Color.FromArgb(78,131,255):Color.FromArgb(42,51,66); b.ForeColor=Color.White; b.Font=new Font("Segoe UI Semibold",9F); b.Cursor=Cursors.Hand; }
        async Task ChooseAndScan(){ using(var d=new FolderBrowserDialog{Description=T(15),ShowNewFolderButton=false}) if(d.ShowDialog(this)==DialogResult.OK){root=d.SelectedPath; await ScanAsync();} }
        async Task ScanAsync()
        {
            scanning=true; scan.Enabled=false; language.Enabled=false; clean.Enabled=false; list.Items.Clear(); data.Clear(); progress.Visible=true; status.Text=T(16); int skipped=0; long total=0;
            await Task.Run(()=>{ var stack=new Stack<string>(); stack.Push(root); while(stack.Count>0){ string dir=stack.Pop(); try{
                foreach(string f in Directory.GetFiles(dir)) try{var fi=new FileInfo(f); if(!fi.Exists)continue; var row=Classify(fi); lock(data){data.Add(row);total+=row.Bytes;}}catch{System.Threading.Interlocked.Increment(ref skipped);}
                foreach(string sub in Directory.GetDirectories(dir)) try{var di=new DirectoryInfo(sub);if((di.Attributes&FileAttributes.ReparsePoint)==0)stack.Push(sub);}catch{System.Threading.Interlocked.Increment(ref skipped);}
            }catch{System.Threading.Interlocked.Increment(ref skipped);}} });
            scanning=false; scan.Enabled=true; language.Enabled=true; progress.Visible=false; Render(); summary.Text=String.Format(T(17),data.Count,Human(total)); status.Text=String.Format(T(18),skipped);
        }
        FileRow Classify(FileInfo fi)
        {
            string p=fi.FullName, low=p.ToLowerInvariant(); string userTemp=Path.GetTempPath(); string localTemp=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"\\Temp";
            bool cache=Under(userTemp,p)||Under(localTemp,p)||low.Contains("\\nvidia\\dxcache\\")||low.Contains("\\nvidia\\glcache\\"); bool safe=cache&&fi.LastWriteTime<DateTime.Now.AddDays(-7);
            string cat=safe?"safe":"review", reason=safe?"safe":cache?"cache":"review";
            string win=Environment.GetFolderPath(Environment.SpecialFolder.Windows).ToLowerInvariant();
            if(low.StartsWith(win)||low.Contains("\\program files\\")||low.Contains("\\program files (x86)\\")||low.EndsWith("pagefile.sys")||low.EndsWith("hiberfil.sys")){cat="protected";safe=false;reason="protected";}
            return new FileRow{Path=p,Bytes=fi.Length,Modified=fi.LastWriteTime,Category=cat,Reason=reason,Safe=safe};
        }
        string Category(string key) { return key=="safe"?T(19):key=="protected"?T(8):T(20); }
        string Reason(string key) { return T(key=="safe"?21:key=="cache"?22:key=="protected"?24:23); }
        static bool Under(string folder,string path){try{string basePath=Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;return Path.GetFullPath(path).StartsWith(basePath,StringComparison.OrdinalIgnoreCase);}catch{return false;}}
        void Render(){if(changingLanguage)return;list.BeginUpdate();list.Items.Clear();IEnumerable<FileRow> q=data.OrderByDescending(x=>x.Bytes);if(filter.SelectedIndex==1)q=q.Where(x=>x.Safe);else if(filter.SelectedIndex==2)q=q.Where(x=>x.Category=="review");else if(filter.SelectedIndex==3)q=q.Where(x=>x.Category=="protected");foreach(var r in q.Take(5000)){var i=new ListViewItem(Category(r.Category));i.SubItems.Add(Human(r.Bytes));i.SubItems.Add(r.Modified.ToString("yyyy-MM-dd HH:mm"));i.SubItems.Add(r.Path);i.Tag=r;i.ToolTipText=Reason(r.Reason);list.Items.Add(i);}list.EndUpdate();UpdateClean();}
        void UpdateClean(){clean.Enabled=list.Items.Cast<ListViewItem>().Any(i=>i.Checked&&i.Tag is FileRow&&((FileRow)i.Tag).Safe);}
        void CleanSelected(){var picked=list.Items.Cast<ListViewItem>().Where(i=>i.Checked&&i.Tag is FileRow&&((FileRow)i.Tag).Safe).Select(i=>(FileRow)i.Tag).ToList();if(picked.Count==0)return;long bytes=picked.Sum(x=>x.Bytes);if(MessageBox.Show(this,String.Format(T(25),picked.Count,Human(bytes),picked[0].Path),T(26),MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;int moved=0,failed=0;foreach(var r in picked)try{if(r.Safe&&File.Exists(r.Path)){FileSystem.DeleteFile(r.Path,UIOption.OnlyErrorDialogs,RecycleOption.SendToRecycleBin);moved++;}}catch{failed++;}MessageBox.Show(this,String.Format(T(27),moved,failed),T(28),MessageBoxButtons.OK,MessageBoxIcon.Information);data.RemoveAll(x=>picked.Contains(x)&&!File.Exists(x.Path));Render();}
        string Human(long b){string[] units={T(29),T(30),T(31),T(32),T(33)};double n=b;int i=0;while(n>=1024&&i<units.Length-1){n/=1024;i++;}return String.Format(System.Globalization.CultureInfo.CurrentCulture,"{0:0.##} {1}",n,units[i]);}
    }
    static class Program { [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainForm());} }
}

