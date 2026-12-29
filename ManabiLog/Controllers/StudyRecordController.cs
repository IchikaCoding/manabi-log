
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManabiLog.Models;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.VisualBasic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using System.ComponentModel;

public class StudyRecordController : Controller
{
    private readonly ManabiLogContext _context;

    public StudyRecordController(ManabiLogContext context)
    {
        _context = context;
    }

    // // ナビゲーションプロパティを使う
    // public async Task PracticeNavigation()
    // {
    //     // recordには何が入っていますか？
    //     StudyRecord record = await _context.StudyRecord.FirstAsync();
    //     var seedData = new JunctionTableModel
    //     {
    //         // IDは省略。なぜなら、外部キーだから？
    //         studyRecord = record,
    //         tag = new Tag { Name = "ナビゲーション練習" },
    //         AddedTagAt = DateTime.Now
    //     };
    //     _context.StudyRecordTags.Add(seedData);
    //     await _context.SaveChangesAsync();
    // }

    // // ナビゲーションプロパティを使って表示してみよう！
    // public async Task<IActionResult> PracticeShow()
    // {
    //     // 〇〇のリストを作成する
    //     var list = await _context.StudyRecordTags.Include(item => item.studyRecord).Include(item => item.tag).ToListAsync();
    //     // ! Listにデータ入れたら画面に表示できそう
    //     var logNameList = new List<ViewModel>();
    //     // 〇〇から一つずつデータ取得
    //     foreach (JunctionTableModel item in list)
    //     {
    //         // 1件ずつの〇〇からタイトルとか、タグの名前も取れそう
    //         var title = item.studyRecord.Title;
    //         var name = item.tag.Name;
    //         var viewModel = new ViewModel();
    //         viewModel.Title = title;
    //         viewModel.Name = name;
    //         logNameList.Add(viewModel);
    //     }
    //     return View(logNameList);
    // }

    public async Task CreatSeedData()
    {
        // ここにListのTagを作る
        Tag tag1 = new Tag()
        {
            Name = "DB"
        };
        Tag tag2 = new Tag()
        {
            Name = "さつまいも"
        }; ;
        var now = DateTime.Now;
        StudyRecord record = new StudyRecord
        {
            StudyDate = DateOnly.FromDateTime(DateTime.Today),
            Title = "いちか丼を学んだ",
            Tags = new List<Tag> { tag1, tag2 },
            CreatedAt = now,
            UpdatedAt = now
        };
        _context.StudyRecord.Add(record);
        await _context.SaveChangesAsync();
    }
    // GET: STUDYRECORDS
    // TODO: tagNameはすべてのタグを選択した場合はnullになるからnull許容型にしてみた✨
    public async Task<IActionResult> Index(string? keyword, string? tagName)
    {
        // StudyRecordのテーブルにはDBがない、Tagsもとってきますよ～って意味
        // IncludeメソッドはEFCoreのものです
        IQueryable<StudyRecord> query = _context.StudyRecord.Include(item => item.Tags);
        List<Tag> tagList = await _context.Tag.ToListAsync();
        string? searchTerm = keyword?.Trim();
        if (!string.IsNullOrWhiteSpace(tagName) && tagName != "all")
        {
            // IEnumerable<StudyRecord>でもあるし、IQueryable<StudyRecord>でもある
            // Anyの戻り値：Bool値でtrueが帰ってきた場合、itemをqueryにaddしてるみたいなイメージ？
            // Anyは、一致するものが1件でもあるならtrue返す
            query = query.Where(item => item.Tags.Any(tag => tag.Name == tagName));
        }
        // TODO: 検索キーワードでタイトルで一致するものがあったらそれをqueryに入れる
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            // TODO: もしContentも見るなら「または」で条件を追加
            query = query.Where(item => item.Title.Contains(searchTerm) ||
                                        (item.Content != null && item.Content.Contains(searchTerm)));
        }

        List<StudyRecord> studyRecord = await query.ToListAsync();
        // studyRecordとtagListが入っているクラス
        var indexModel = new IndexModel()
        {
            StudyRecords = studyRecord,
            Tags = tagList,
            SearchTerm = searchTerm
        };
        return View(indexModel);
        // // 一覧に表示するデータはこれ↓
        // List<StudyRecord> studyRecord = await _context.StudyRecord.Include(item => item.Tags).ToListAsync();
        // // StudyRecord型の行ごとのデータをListで持っておくための変数
        // List<StudyRecord> list = new List<StudyRecord>();
        // // 引数としてもらってきたデータを、使って検索キーワードとする。
        // // もしtagNameがallなら、すべて表示する。タグを一つ絞っていたら、tagがそれと一致するデータのみ表示する
        // // `!string.IsNullOrEmpty(tagName)` は条件に追加しておこう！
        // // →nullのときにif文にはいっちゃうと、tagName == tag.Nameが一致しないからstudyRecordがnullで上書きされちゃう
        // // ! なんでセレクトは見た目上、初期値が「すべてのタグ」に見えるの？
        // // option要素にselected属性を追加した。初期値をnullから"all"になるようにしました♪
        // // TODO: すべてのタグは"all"よりnullのほうが一般的
        // if (!string.IsNullOrEmpty(tagName) && tagName != "all")
        // {
        //     // 一覧に表示されているTagの中で一致する
        //     // 一覧に表示されているデータのタグを一件ずつ見る
        //     // TODO: foreach文で書くとSQLが無駄多めらしい。
        //     // →LINQで書くといい感じらしい！
        //     foreach (var item in studyRecord)
        //     {
        //         // Anyメソッドを使用して、タグ名とフィルターしたタグが一致するデータがあるならtrue
        //         // trueの場合、listに追加する
        //         if (item.Tags.Any(tag => tag.Name == tagName))
        //         {
        //             list.Add(item);
        //         }
        //         //     foreach (var tag in item.Tags)
        //         //     {
        //         //         if (tagName == tag.Name)
        //         //         {
        //         //             list.Add(item);
        //         //         }
        //         //     }
        //         // if (result != null)
        //         // {
        //         //     list.Add(result);
        //         // }
        //     }
        //     // var result = StudyRecord.Select(item => item.Tags)
        //     // ! これはどうして上書きするの？
        //     // 例：studyRecord = list;がない、View(list)にしたとする
        //     // 初回表示時：list が空の状態。これだとif文スキップ、View(list)で空のlistが送られる。→一覧画面に表示されない
        //     // →だから毎回studyRecordをViewに渡すことが決定する。するとフィルターした結果をstudyRecordが参照できるようにしておく必要がある。
        //     // →listが最新化されたらそれでstudyRecordを上書きする必要がある！
        //     studyRecord = list;
        // }
        // // keywordがあるなら、タイトルでそれと一致するデータがあるか調べて、あるならそれを表示
        // // タイトルの一部と一致しているかどうかを調べる処理は知りません汗

        // // DBからStudyRecordテーブルを取得します。
        // // DBには保存されていないけど、ナビゲーションプロパティとして追加されているTagsも含めて取得します　という意味？
        // return View(studyRecord);
    }

    // GET: STUDYRECORDS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studyrecord = await _context.StudyRecord
            .Include(record => record.Tags)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (studyrecord == null)
        {
            return NotFound();
        }

        return View(studyrecord);
    }

    // GET: STUDYRECORDS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: STUDYRECORDS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,StudyDate,Title,Tags,Content,Learned,Memo,CreatedAt,UpdatedAt")] StudyRecord studyrecord, string? tagInput)
    {
        // コンパイラーには、`null` が入らないと確認できないらしい。だからreturnを書かないと` Name = tagInput`で警告になる
        if (string.IsNullOrWhiteSpace(tagInput))
        {
            ModelState.AddModelError(
                "TagInput", "タグを入力してください"
            );
            return View(studyrecord);
        }
        // ModelStateは入力値とかエラーとかが記録されている
        // IsValidは有効ですか？Yes👉️True
        if (ModelState.IsValid)
        {
            // ここでtagInput変数を使用したい
            // studyrecordのTagsのListに保存したい
            // TODO: ここで自動採番されちゃおう。Tagを上書きする感じで書きたい
            // TagのDBを取得して、一致するNameがないかチェック、一致するものがあるならそのタグを使う
            Tag? tag = await _context.Tag.FirstOrDefaultAsync(tag => tag.Name == tagInput);
            // tagがないなら、新規で作成
            if (tag == null)
            {
                tag = new Tag()
                {
                    Name = tagInput
                };
            }
            studyrecord.Tags.Add(tag);
            // studyRecordDbのタグから、tagInputと一致するものがないか探す
            // もし一致するものがあるなら、そのタグを使用
            // foreach (var item in studyRecordDb)
            // {

            //     if (item.Tags.Any(tag => tag.Name == tagInput))
            //     {
            //         foreach (var tag in item.Tags)
            //         {
            //             studyrecord.Tags.Add(tag);
            //         }
            //     }
            // }


            // IEnumerable<StudyRecord> studyRecords = studyRecordDb.Where(studyRecord => studyRecord.Tags.Any(tag => tag.Name == tagInput));
            // studyRecordsのTagsからtagInputと一致するタグを取得して、そのタグを使用
            // var tagObj = new Tag()
            // {
            //     // どうしてここでNull参照の可能性が出てくるの？
            //     // 手前のif文で早期リターンしていなかったから。
            //     Name = tagInput
            // };
            // studyrecord.Tags = new List<Tag> { tagObj };
            // 作成時間と更新時間を入力
            // nowは2回使うから、最初に作っておくといい（天才✨️）
            var now = DateTime.Now;
            studyrecord.CreatedAt = now;
            studyrecord.UpdatedAt = now;

            _context.Add(studyrecord);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(studyrecord);
    }

    // GET: STUDYRECORDS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // TODO: インスタンスを作成するところからスタート
        var studyRecordEditModel = await _context.StudyRecord.Where(record => record.Id == id)
                                                    .Select(record => new StudyRecordEditModel
                                                    {
                                                        Id = record.Id,
                                                        StudyDate = record.StudyDate,
                                                        Title = record.Title,
                                                        Tags = record.Tags.Select(tag => new TagEditModel
                                                        {
                                                            Id = tag.Id,
                                                            Name = tag.Name
                                                        }).ToList(),
                                                        Content = record.Content,
                                                        Learned = record.Learned,
                                                        Memo = record.Memo,
                                                        CreatedAt = record.CreatedAt,
                                                        UpdatedAt = record.UpdatedAt
                                                    })
                                                    .FirstOrDefaultAsync();

        // 以下の処理はOK。変数名だけ変える
        if (studyRecordEditModel == null)
        {
            return NotFound();
        }
        return View(studyRecordEditModel);
    }

    // POST: STUDYRECORDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    // TODO: どうやってIdをもらってきたの？
    // Bindは不要らしい。ASP.NET Core MVC がもともとやってくれる。TagsもBindなしで取得できそうだった。
    public async Task<IActionResult> Edit(int? id, [Bind("Id,StudyDate,Title,Tags,Content,Learned,Memo,CreatedAt,UpdatedAt")] StudyRecordEditModel form)
    {
        // IDが無い時があるらしい
        if (id != form.Id)
        {
            return NotFound();
        }
        // StudyRecordがあるのかどうかを確認
        if (!ModelState.IsValid)
        {
            // 編集のために入力したデータは、エラーになっても消えないようにしている
            return View(form);
        }

        // DBのデータを取得する
        var dbStudyRecord = await _context.StudyRecord.Include(record => record.Tags).FirstOrDefaultAsync(record => record.Id == id);
        if (dbStudyRecord == null)
        {
            return NotFound();
        }
        var tagsToSave = await BuildTagsToSaveAsync(dbStudyRecord.Tags, form.Tags);
        // tagsToSaveが0件の時は
        if (tagsToSave.Count == 0)
        {
            ModelState.AddModelError(nameof(form.Tags), "Tagを１件以上追加してください");
            return View(form);
        }
        // DBのデータを入力値で上書き
        dbStudyRecord.StudyDate = form.StudyDate;
        dbStudyRecord.Title = form.Title;
        dbStudyRecord.Content = form.Content;
        dbStudyRecord.Learned = form.Learned;
        dbStudyRecord.Memo = form.Memo;
        dbStudyRecord.UpdatedAt = DateTime.Now;
        dbStudyRecord.Tags.Clear();
        dbStudyRecord.Tags.AddRange(tagsToSave);

        try
        {
            // 上書きしたデータをDBに反映させる
            // _context.Add(dbStudyRecord);
            // ExecuteUpdate を使う方法（EF Core 7.0以降）もあるよ。
            // _context.Update(dbStudyRecord);をしない理由は、上書きしたプロパティだけ自動で更新したいから。
            await _context.SaveChangesAsync();
        }
        // DbUpdateConcurrencyExceptionは、同時編集とかが原因で発生するエラー
        catch (DbUpdateConcurrencyException) when (!StudyRecordExists(form.Id))
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
        // ! もしかしたらTagを編集した場合、IDが一致するほかのタグまで更新されちゃうかも。
    }

    // 日本語で流れメモっておいたらかけたよ✨
    private async Task<List<Tag>> BuildTagsToSaveAsync(List<Tag> currentTags, List<TagEditModel> submittedTags)
    {
        // 空のリストを作っておく
        List<Tag> tagsToSave = new List<Tag>();
        // 送られたタグ一覧から「空欄とかnullとかある」、「一覧に既に登録されている」の場合はループをスキップ
        foreach (var submittedTag in submittedTags)
        {
            var submittedName = submittedTag.Name;
            if (string.IsNullOrWhiteSpace(submittedName))
            {
                continue;
            }
            // var temp = tagsToSave.FirstOrDefault(tag => tag.Name == submittedName);
            if (tagsToSave.Any(tag => tag.Name == submittedName))
            {
                continue;
            }
            // tagsToSaveを最新化する（メモをみながら書く）
            var tagToSave = currentTags.FirstOrDefault(currentTag => currentTag.Name == submittedName);
            if (tagToSave == null)
            {
                tagToSave = await _context.Tag.FirstOrDefaultAsync(tag => tag.Name == submittedName);
            }
            tagsToSave.Add(tagToSave ?? new Tag { Name = submittedName });
        }

        return tagsToSave;
    }

    // どうしてメソッド内で更新しただけなのに、currentTags.Add(tag);で更新できるのか？
    // →引数のcurrentTagsはdbStudyRecord.Tagsを参照。dbStudyRecord.TagsはDBを参照。
    // →DBは、currentTagsが更新されたらdbStudyRecordも更新される
    // →参照型が見失いがち( ；∀；)
    // private async Task<bool> UpdateTagsAsync(List<Tag> currentTags, List<TagEditModel> submittedTags)
    // {
    //     // 最終のTagListを格納するための変数
    //     List<Tag> tagsToSave = new List<Tag>();
    //     // タグはListだからforeachとかでぐるぐる回す、1件ずつ更新させる
    //     // TODO: 元のタグとの紐づけは解除する以下のコードのなかで、「DBにあるタグを利用するならそれと紐づけ」を実装。
    //     foreach (var submittedTag in submittedTags)
    //     {
    //         // 入力されたタグがないときに、空欄でも保存したい
    //         if (string.IsNullOrWhiteSpace(submittedTag.Name))
    //         {
    //             // 今見てる学習記録と、タグの紐づけを削除
    //             // DELETE FROM StudyRecordTags WHERE currentTagsのなかでIDとタグのIDが一致するとき;
    //             //　比較処理とかせず、そのまま保存処理に入る
    //             // ! continueは、foreachとかループの今回の処理を飛ばして次の処理に進むやつ
    //             continue;
    //         }

    //         // tagのIDと一致するデータをDBから取得する
    //         // ! FirstOrDefaultは一致するデータがない場合null（シーケンスが消す既定値）を返す！
    //         // dbTagがnull：今回入力したタグがDBにないとき
    //         // itemはDBのTag1件、tagは入力されたタグ1件→DBに存在しない
    //         // 入力したtagのIDは、前回のタグのIDと一致している（表示名だけ新規のタグが入っている感じ）。
    //         // ! →だから前回のタグが取得可能
    //         Tag? originalTag = currentTags.FirstOrDefault(currentTag => currentTag.Id == submittedTag.Id);
    //         // TODO: 外す対象を探しているらしい。外す対象がdbTagに入る？
    //         if (originalTag == null)
    //         {
    //             return false;
    //         }
    //         // 編集で入力されたタグはDBにあった状態→それをtagToSaveとして保存する
    //         var tagToSave = originalTag;
    //         // 取得したデータを入力値で上書き
    //         // こっちに来たってことはDBにはあるタグだけど修正前のタグとは変わっている場合
    //         // ＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝↓2026年12月26日↓＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝＝
    //         // 前回のタグと編集後のタグを比較
    //         if (originalTag.Name != submittedTag.Name)
    //         {
    //             // TODO: tagsToSaveに値が入っているのかわからない(T_T)
    //             var replacementTag = tagsToSave.FirstOrDefault(item => item.Name == submittedTag.Name);

    //             // Tagテーブルに今回のデータがあるのか見る
    //             // TODO: `??= `とはなに？
    //             // 左がnullのときだけ右の結果をいれる
    //             replacementTag ??= await _context.Tag.FirstOrDefaultAsync(item => item.Name == submittedTag.Name);
    //             // replacementTagがないなら新しく作る
    //             // TODO: `Tag(){ Name = tag.Name }`だとダメなの？
    //             tagToSave = replacementTag ?? new Tag { Name = submittedTag.Name };
    //         }
    //         // tagToSaveがListに保存されてなかったら、追加
    //         if (!tagsToSave.Contains(tagToSave))
    //         {
    //             tagsToSave.Add(tagToSave);
    //         }
    //     }
    //     // 上のforeachでtagsToSave（編集後のタグ一覧）は最新化されている
    //     currentTags.RemoveAll(tag => !tagsToSave.Contains(tag));
    //     foreach (var tag in tagsToSave)
    //     {
    //         if (!currentTags.Contains(tag))
    //         {
    //             currentTags.Add(tag);
    //         }
    //     }
    //     return true;
    // }



    // GET: STUDYRECORDS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studyrecord = await _context.StudyRecord
            .Include(record => record.Tags)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (studyrecord == null)
        {
            return NotFound();
        }

        return View(studyrecord);
    }

    // POST: STUDYRECORDS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var studyrecord = await _context.StudyRecord.FindAsync(id);
        if (studyrecord != null)
        {
            _context.StudyRecord.Remove(studyrecord);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool StudyRecordExists(int? id)
    {
        return _context.StudyRecord.Any(e => e.Id == id);
    }
    // TagのIDでアクセスした時にDBからTagテーブルを参照して、データを渡す
    // Viewでデータを受け取ったらTagのViewにTagデータを表示する
    public async Task<IActionResult> Tag(int? id)
    {
        var recordFromDb = await _context.StudyRecord.Include(record => record.Tags).FirstOrDefaultAsync(record => record.Id == id);
        if (recordFromDb == null)
        {
            return NotFound();
        }
        // どうしてか、List<Tags>?だとTagsがないと言われます。どうして？
        var tagListFromDb = recordFromDb.Tags;
        return View(tagListFromDb);
    }
    public async Task<IActionResult> Practice(int id)
    {
        // FindAsync を使って、主キーが id の学習記録を取得してください
        var log = await _context.StudyRecord.FindAsync(id);
        if (log == null)
        {
            return NotFound();
        }
        return View(log);

        // var log = await _context.StudyRecord.FirstOrDefaultAsync(record => record.Id == id);
        // return View(log);
        // ここでクエリ実行する👉️EF Coreの追跡に入る👉️この時点でstateはDetachedで追跡中になる。
        // var log = await _context.StudyRecord.Include(record => record.Tags).FirstOrDefaultAsync(record => record.Id == id);
        // if (log == null)
        // {
        //     return NotFound();
        // }
        // // ここではDBを修正していないので、StateはUnchangedになる。
        // var state = _context.Entry(log).State;
        // return View(log);
    }
}
