const skills={Listening:"Nghe",Speaking:"Nói",Reading:"Đọc",Writing:"Viết"};
const ages={Child:"Trẻ em",Teen:"Thiếu niên",Adult:"Người lớn",PreferNotToSay:"Chưa chọn tuổi"};
const days=[1,7,30];
const validCount=n=>Number.isSafeInteger(n)&&n>=0&&n<=2147483647;
export function histories(items,slot){
  const groups=new Map();
  for(const {key,value} of items){
    const match=/^(?:Learner([12])\.)?EnglishAdventure\.History\.v1\.(Child|Teen|Adult|PreferNotToSay)\.([ABC][12])\.(Listening|Speaking|Reading|Writing)$/.exec(key);
    if(!match||Number(match[1]||0)!==slot)continue;
    let h;
    try{h=JSON.parse(value)}catch{continue}
    if(!h||![h.attempts,h.passed,h.assisted,h.start,h.retry,h.stage].every(validCount)||h.passed>h.attempts||h.stage>3)continue;
    const group=match[3]+" · "+ages[match[2]];
    if(!groups.has(group))groups.set(group,{});
    groups.get(group)[match[4]]=h;
  }
  return groups;
}

export function report(group,today){
  const scores=[],reviews=[],due=[];
  for(const [skill,label] of Object.entries(skills)){
    const h=group[skill];
    scores.push([label,h?.attempts?h.passed+"/"+h.attempts:"—",h?String(h.assisted):"—"]);
    reviews.push([label,...days.map(day=>h?.["day"+day]===1?"Đạt":h?.["day"+day]===-1?"Sai":"—")]);
    if(!h)continue;
    const date=h.retry||(h.start&&h.stage<3?h.start+days[h.stage]:0);
    if(date>0&&date<100000)due.push({date,label});
  }
  due.sort((a,b)=>a.date-b.date);
  const now=due.filter(item=>item.date<=today);
  let next="Hãy tiếp tục luyện bốn kỹ năng trong Thư viện.";
  if(now.length)next="Đến hạn ôn hôm nay · "+now.map(item=>item.label).join(", ");
  else if(due.length)next="Ôn "+due[0].label.toLowerCase()+" vào "+new Date(Date.UTC(2020,0,1+due[0].date)).toLocaleDateString("vi-VN",{timeZone:"UTC"})+".";
  return {scores,reviews,next};
}

export function show(data){
  const $=id=>document.getElementById(id);
  function rows(id,records){
    $(id).replaceChildren(...records.map(record=>{
      const tr=document.createElement("tr");
      record.forEach((text,i)=>{
        const cell=document.createElement(i?"td":"th");
        if(!i)cell.scope="row";
        cell.textContent=text;
        tr.append(cell);
      });
      return tr;
    }));
  }
  $("filters").hidden=false;
  $("profile").value=String(data.active);
  function selectProfile(){
    const groups=histories(data.items,Number($("profile").value));
    $("group").replaceChildren(...Array.from(groups.keys()).sort().map(label=>new Option(label,label)));
    $("groupLabel").hidden=$("results").hidden=!groups.size;
    if(!groups.size){
      $("next").textContent="Chưa có kết quả cho hồ sơ này. Vào Thư viện trong game và hoàn thành một bài luyện.";
      return;
    }
    $("group").onchange=()=>{
      const d=new Date();
      const today=(Date.UTC(d.getFullYear(),d.getMonth(),d.getDate())-Date.UTC(2020,0,1))/86400000;
      const view=report(groups.get($("group").value),today);
      rows("scores",view.scores);
      rows("reviews",view.reviews);
      $("next").textContent=view.next;
    };
    $("group").onchange();
  }
  $("profile").onchange=selectProfile;
  selectProfile();
}
