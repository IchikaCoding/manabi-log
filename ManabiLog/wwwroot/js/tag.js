// closest(".tag-row") でボタンを囲む行を探すところを探す

// document.addEventListener("click", (e) => {
//   const row = e.target.closest(".tag-row");
//   if (!row) return;
//   if (e.target.closest(input)) {
//     row.remove();
//   }
// });

// マイナスボタンの要素を取得したい
// どのタグのマイナスボタンを押したかを知りたい
// input要素にid属性あり、その値から要素指定
// コンソール出力

// const tagInputEl = document.getElementById("Tags_0__Name");
// const tagDeleteBtnEl = document.querySelector(".tag-delete-button");
// すべてのボタン要素にイベント追加
// tagDeleteBtnEl.addEventListener("click", (e) => {
//   console.log(
//     "this=%o parent=%o",
//     e.currentTarget,
//     e.currentTarget.parentElement,
//   );
// });

// ①ボタン１つずつにIDをつけて、そのIDを取得
// ②親要素の中にあるhidden属性のinputタグからタグの番号を取得

// ③押されたボタンの親要素（tag-rowクラス）を消す

// まずクリックされたボタン（tagDeleteBtnEl）の親要素（tag-rowクラス）を見つける
// その行を削除する
function deleteTagBtn() {
  const tagDeleteBtnEl = document.querySelector(".tag-delete-button");
  tagDeleteBtnEl.addEventListener("click", (e) => {
    //   console.log(
    //     "this=%o parent=%o",
    //     e.currentTarget,
    //     e.currentTarget.parentElement,
    //   );
    const parentEl = e.currentTarget.closest(".tag-row");
    parentEl.remove();
    console.log("parentEl", parentEl);
  });
}
deleteTagBtn();

function addTagBtn() {
  const tagAddBtnEl = document.querySelector(".tag-add-button");
  tagAddBtnEl.addEventListener("click", (e) => {
    const tagRowsEl = document.getElementById("tag-rows");
    // console.log("tagAddBtnEl", tagAddBtnEl);
    // 行から要素を作成
    const divEl = document.createElement("div");
    const inputEl = document.createElement("input");
    const deleteBtnEl = document.createElement("button");
    inputEl.classList.add("form-control");
    // deleteBtnElにはいろいろ追加。（aria-label, type, textContent）
    deleteBtnEl.classList.add("tag-delete-button", "btn");
    // divElのクラスにtag-rowを追加
    divEl.classList.add("tag-row");
    divEl.append(inputEl);
    divEl.append(deleteBtnEl);
    // 追加する場所がtag-rowクラスの下になってしまった
    tagRowsEl.append(divEl);
  });
  // イベント追加？
  // Formが送信されたら、input要素にname属性を追加してフォーム送信できるようにする
}

addTagBtn();
