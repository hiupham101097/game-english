const regions = ["Forest", "Dungeon", "Battlefield"];
const labels = [["Quái Rêu","Lá Rừng"],["Vệ Binh Đá","Đá Vọng Âm"],["Giáp Cổ","Khiên Cổ"]];
export function validateGuardians(data) {
  const expected = new Set(regions.flatMap(area => ["A1","A2","B1","B2","C1","C2"].map(level => area + level)));
  const prompts = new Set();
  const text = (v,n) => typeof v === "string" && v.trim() === v && v.length > 0 && v.length <= n &&
    !/[<>/\u0000-\u001f]/u.test(v);
  if (!Array.isArray(data?.items) || data.items.length !== 18) return false;
  for (const q of data.items) {
    if (!q || typeof q.level !== "string" || !expected.delete(q.region + q.level) || !regions.includes(q.region) ||
        ![q.lines,q.answers,q.others].every(a => Array.isArray(a) && a.length === 2) ||
        !q.lines.every(x => text(x,180)) || ![...q.answers,...q.others].every(x => text(x,48)) ||
        q.answers.some((a,i) => a.toLowerCase() === q.others[i].toLowerCase()) ||
        ![q.firstNote,q.note,q.focus,q.example].every(x => text(x,220)) ||
        !text(q.speaking,145) || prompts.has(q.speaking) || !text(q.monster,12) || !text(q.badge,12)) return false;
    prompts.add(q.speaking);
  }
  return true;
}

export function initialGuardians(base) {
  const items = base.items.map(q => {
    const [monster,badge] = labels[regions.indexOf(q.region)];
    return {...q, monster, badge};
  });
  return {revision:0,items};
}
