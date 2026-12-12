using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

namespace ValumeCreatif
{
    sealed class FileRow { public string Path, Category, Reason; public long Bytes; public DateTime Modified; public bool Safe; }

    sealed class MainForm : Form
    {
        readonly ListView list = new ListView();
        readonly Label summary = new Label(), status = new Label();
        readonly ProgressBar progress = new ProgressBar();
        readonly Button scan = new Button(), clean = new Button(), insights = new Button();
        readonly ComboBox filter = new ComboBox();
        readonly List<FileRow> data = new List<FileRow>();
        string root; bool scanning;

        public MainForm()
        {
            Text = "Valume Creatif"; MinimumSize = new Size(920, 620); Size = new Size(1120, 760);
            StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(18,22,30); ForeColor = Color.FromArgb(231,236,244); Font = new Font("Segoe UI",9F);
            BuildUi();
        }
        void BuildUi()
        {
            var shell = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=1, RowCount=4, Padding=new Padding(22), BackColor=BackColor };
            shell.RowStyles.Add(new RowStyle(SizeType.Absolute,72)); shell.RowStyles.Add(new RowStyle(SizeType.Absolute,72)); shell.RowStyles.Add(new RowStyle(SizeType.Percent,100)); shell.RowStyles.Add(new RowStyle(SizeType.Absolute,36)); Controls.Add(shell);
            var head = new Panel { Dock=DockStyle.Fill };
            head.Controls.Add(new Label { Text="Valume Creatif", Font=new Font("Segoe UI Semibold",22F), ForeColor=Color.White, AutoSize=true, Location=new Point(0,0) });
            head.Controls.Add(new Label { Text="DISK SPACE REVIEW     â€¢     by okankrkc", Font=new Font("Segoe UI",9F), ForeColor=Color.FromArgb(145,161,184), AutoSize=true, Location=new Point(3,42) }); shell.Controls.Add(head,0,0);
            var bar = new Panel { Dock=DockStyle.Fill, BackColor=Color.FromArgb(27,33,44) };
            SetupButton(scan,"KlasÃ¶r seÃ§ ve tara",true); scan.SetBounds(14,16,155,38); scan.Click += async (s,e)=>await ChooseAndScan();
            SetupButton(clean,"SeÃ§ilen adaylarÄ± Geri DÃ¶nÃ¼ÅŸÃ¼m Kutusu'na taÅŸÄ±",false); clean.SetBounds(181,16,302,38); clean.Enabled=false; clean.Click += (s,e)=>CleanSelected();
            SetupButton(insights,"Proje istatistikleri â†—",false); insights.SetBounds(700,16,174,38); insights.Click+=(s,e)=>Process.Start("https://okankrkc.github.io/Valume-Creatif/");
            filter.DropDownStyle=ComboBoxStyle.DropDownList; filter.Items.AddRange(new object[]{"TÃ¼m sonuÃ§lar","GÃ¼venli adaylar","Ä°ncele","Sistem / korunan"}); filter.SelectedIndex=0; filter.SetBounds(500,20,185,32); filter.SelectedIndexChanged+=(s,e)=>Render();
            bar.Controls.Add(scan); bar.Controls.Add(clean); bar.Controls.Add(filter); bar.Controls.Add(insights); shell.Controls.Add(bar,0,1);
            var area = new Panel { Dock=DockStyle.Fill, Padding=new Padding(0,12,0,0) };
            summary.Text="Bir klasÃ¶r veya sÃ¼rÃ¼cÃ¼ seÃ§in. Tarama dosya adlarÄ±nÄ± ve boyutlarÄ±nÄ± listeler; iÃ§erikleri okumaz."; summary.ForeColor=Color.FromArgb(190,202,219); summary.Dock=DockStyle.Top; summary.Height=34; summary.TextAlign=ContentAlignment.MiddleLeft;
            list.Dock=DockStyle.Fill; list.View=View.Details; list.FullRowSelect=true; list.CheckBoxes=true; list.HideSelection=false; list.BackColor=Color.FromArgb(24,29,39); list.ForeColor=Color.FromArgb(225,232,242); list.BorderStyle=BorderStyle.None;
            list.Columns.Add("KATEGORÄ°",140); list.Columns.Add("BOYUT",95); list.Columns.Add("DEÄÄ°ÅTÄ°RÄ°LME",145); list.Columns.Add("DOSYA KONUMU",650);
            list.ItemChecked+=(s,e)=>{ if(!scanning && e.Item.Checked && e.Item.Tag is FileRow && !((FileRow)e.Item.Tag).Safe) e.Item.Checked=false; UpdateClean(); };
            progress.Dock=DockStyle.Bottom; progress.Height=5; progress.Style=ProgressBarStyle.Marquee; progress.Visible=false;
            area.Controls.Add(list); area.Controls.Add(summary); area.Controls.Add(progress); shell.Controls.Add(area,0,2);
            status.Text="Yerel tarama â€¢ Bireysel kullanÄ±m Ã¼cretsiz â€¢ Kurumsal lisans Ã¼cretli â€¢ LinkedIn: linkedin.com/in/okankarakoc"; status.ForeColor=Color.FromArgb(137,151,173); status.Dock=DockStyle.Fill; status.TextAlign=ContentAlignment.MiddleLeft; shell.Controls.Add(status,0,3);
        }
        void SetupButton(Button b,string text,bool primary){ b.Text=text; b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0; b.BackColor=primary?Color.FromArgb(78,131,255):Color.FromArgb(42,51,66); b.ForeColor=Color.White; b.Font=new Font("Segoe UI Semibold",9F); b.Cursor=Cursors.Hand; }
        async Task ChooseAndScan(){ using(var d=new FolderBrowserDialog{Description="Ä°ncelenecek klasÃ¶rÃ¼ veya sÃ¼rÃ¼cÃ¼yÃ¼ seÃ§in.",ShowNewFolderButton=false}) if(d.ShowDialog(this)==DialogResult.OK){root=d.SelectedPath; await ScanAsync();} }
        async Task ScanAsync()
        {
            scanning=true; scan.Enabled=false; clean.Enabled=false; list.Items.Clear(); data.Clear(); progress.Visible=true; status.Text="TaranÄ±yorâ€¦ eriÅŸilemeyen klasÃ¶rler atlanÄ±r."; int skipped=0; long total=0;
            await Task.Run(()=>{ var stack=new Stack<string>(); stack.Push(root); while(stack.Count>0){ string dir=stack.Pop(); try{
                foreach(string f in Directory.GetFiles(dir)) try{var fi=new FileInfo(f); if(!fi.Exists)continue; var row=Classify(fi); lock(data){data.Add(row);total+=row.Bytes;}}catch{System.Threading.Interlocked.Increment(ref skipped);}
                foreach(string sub in Directory.GetDirectories(dir)) try{var di=new DirectoryInfo(sub);if((di.Attributes&FileAttributes.ReparsePoint)==0)stack.Push(sub);}catch{System.Threading.Interlocked.Increment(ref skipped);}
            }catch{System.Threading.Interlocked.Increment(ref skipped);}} });
            scanning=false; scan.Enabled=true; progress.Visible=false; Render(); summary.Text=String.Format("{0:N0} dosya â€¢ {1} toplam â€¢ en bÃ¼yÃ¼k dosyalar Ã¼stte",data.Count,Human(total)); status.Text=String.Format("Tarama tamamlandÄ± â€¢ {0} eriÅŸim hatasÄ±/atlanmÄ±ÅŸ klasÃ¶r â€¢ Dosya iÃ§erikleri okunmadÄ±.",skipped);
        }
        FileRow Classify(FileInfo fi)
        {
            string p=fi.FullName, low=p.ToLowerInvariant(); string userTemp=Path.GetTempPath(); string localTemp=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"\\Temp";
            bool cache=Under(userTemp,p)||Under(localTemp,p)||low.Contains("\\nvidia\\dxcache\\")||low.Contains("\\nvidia\\glcache\\"); bool safe=cache&&fi.LastWriteTime<DateTime.Now.AddDays(-7);
            string cat=safe?"GÃ¼venli aday":"Ä°ncele", reason=safe?"GeÃ§ici/cache konumunda ve 7 gÃ¼nden eski; bazÄ± uygulamalar yeniden oluÅŸturabilir.":cache?"GeÃ§ici/cache dosyasÄ±; yakÄ±n zamanda kullanÄ±lmÄ±ÅŸ olabilir.":"KiÅŸisel dosya olabilir; silmeden Ã¶nce doÄŸrulayÄ±n.";
            string win=Environment.GetFolderPath(Environment.SpecialFolder.Windows).ToLowerInvariant();
            if(low.StartsWith(win)||low.Contains("\\program files\\")||low.Contains("\\program files (x86)\\")||low.EndsWith("pagefile.sys")||low.EndsWith("hiberfil.sys")){cat="Sistem / korunan";safe=false;reason="Windows veya kurulu uygulama alanÄ±; temizleme adayÄ± yapÄ±lmaz.";}
            return new FileRow{Path=p,Bytes=fi.Length,Modified=fi.LastWriteTime,Category=cat,Reason=reason,Safe=safe};
        }
        static bool Under(string folder,string path){try{string basePath=Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;return Path.GetFullPath(path).StartsWith(basePath,StringComparison.OrdinalIgnoreCase);}catch{return false;}}
        void Render(){list.BeginUpdate();list.Items.Clear();IEnumerable<FileRow> q=data.OrderByDescending(x=>x.Bytes);if(filter.SelectedIndex==1)q=q.Where(x=>x.Safe);else if(filter.SelectedIndex==2)q=q.Where(x=>x.Category=="Ä°ncele");else if(filter.SelectedIndex==3)q=q.Where(x=>x.Category=="Sistem / korunan");foreach(var r in q.Take(5000)){var i=new ListViewItem(r.Category);i.SubItems.Add(Human(r.Bytes));i.SubItems.Add(r.Modified.ToString("yyyy-MM-dd HH:mm"));i.SubItems.Add(r.Path);i.Tag=r;i.ToolTipText=r.Reason;list.Items.Add(i);}list.EndUpdate();UpdateClean();}
        void UpdateClean(){clean.Enabled=list.Items.Cast<ListViewItem>().Any(i=>i.Checked&&i.Tag is FileRow&&((FileRow)i.Tag).Safe);}
        void CleanSelected(){var picked=list.Items.Cast<ListViewItem>().Where(i=>i.Checked&&i.Tag is FileRow&&((FileRow)i.Tag).Safe).Select(i=>(FileRow)i.Tag).ToList();if(picked.Count==0)return;long bytes=picked.Sum(x=>x.Bytes);if(MessageBox.Show(this,String.Format("{0} eski geÃ§ici/cache dosyasÄ± ({1}) Geri DÃ¶nÃ¼ÅŸÃ¼m Kutusu'na taÅŸÄ±nacak.\n\nÄ°lk dosya: {2}\n\nDevam edilsin mi?",picked.Count,Human(bytes),picked[0].Path),"TemizliÄŸi gÃ¶zden geÃ§ir",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;int moved=0,failed=0;foreach(var r in picked)try{if(r.Safe&&File.Exists(r.Path)){FileSystem.DeleteFile(r.Path,UIOption.OnlyErrorDialogs,RecycleOption.SendToRecycleBin);moved++;}}catch{failed++;}MessageBox.Show(this,String.Format("Geri DÃ¶nÃ¼ÅŸÃ¼m Kutusu'na taÅŸÄ±nan: {0}\nBaÅŸarÄ±sÄ±z: {1}",moved,failed),"Ä°ÅŸlem tamamlandÄ±",MessageBoxButtons.OK,MessageBoxIcon.Information);data.RemoveAll(x=>picked.Contains(x)&&!File.Exists(x.Path));Render();}
        static string Human(long b){string[] units={"B","KB","MB","GB","TB"};double n=b;int i=0;while(n>=1024&&i<units.Length-1){n/=1024;i++;}return String.Format("{0:0.##} {1}",n,units[i]);}
    }
    static class Program { [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainForm());} }
}

