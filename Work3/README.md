# Work3 — Control Flow และ Student Score Analyzer

แบบฝึก WS01–WS09 ครอบคลุมเงื่อนไข ลูป และคำสั่งควบคุมลูป ส่วน WS10 ใช้แนวคิดเหล่านี้ในโปรแกรมเดียวที่ตัดเกรด สรุปคะแนนกลุ่ม สร้างตารางผลคูณ และค้นหา ID

## วิธีรัน

ใช้ .NET SDK 10 จากโฟลเดอร์หลักของ repository

~~~powershell
dotnet run --project Work3/Chapter03Workshop
dotnet run --project Work3/Chapter03Workshop --property:Checkpoint=WS01
~~~

คำสั่งแรกเปิด Student Score Analyzer ของ WS10 คำสั่งที่สองรัน WS01 ผ่านโปรเจกต์เดิม เปลี่ยนค่า Checkpoint เป็น Starter หรือ WS02 ถึง WS09 เพื่อรันขั้นอื่น แบบฝึกที่ใช้ int.Parse หรือ decimal.Parse ใช้ข้อมูลตัวเลขตามโจทย์ ส่วน WS06 และ WS10 มีการตรวจสอบข้อมูลด้วย TryParse

## ภาพขั้นตอน

| แบบฝึก | สิ่งที่ทดสอบ | ภาพ |
| --- | --- | --- |
| Setup | เปิดโปรเจกต์และรัน Starter | [00 — Setup](screenshots/00-setup.png) |
| WS01 | คะแนน 49 ไม่ผ่านและ 50 ผ่าน | [01 — Pass / fail](screenshots/01-ws01.png) |
| WS02 | ตัดเกรดตามช่วงคะแนน | [02 — Grade](screenshots/02-ws02.png) |
| WS03 | ส่วนลดสมาชิกและยอดซื้อขั้นต่ำ | [03 — Discount](screenshots/03-ws03.png) |
| WS04 | บวก ลบ และตรวจตัวเลือกเมนู | [04 — Calculator](screenshots/04-ws04.png) |
| WS05 | หาผลรวม 1 ถึง n และติดตามค่าทีละรอบ | [05 — Summation](screenshots/05-ws05.png) |
| WS06 | ขอคะแนนใหม่เมื่อข้อมูลไม่ถูกต้อง | [06 — Validation](screenshots/06-ws06.png) |
| WS07 | วนเมนูจนเลือก 0 | [07 — Repeat menu](screenshots/07-ws07.png) |
| WS08 | หยุดเมื่อพบเลขเป้าหมายและข้ามเลขคู่ | [08 — Break / continue](screenshots/08-ws08.png) |
| WS09 | สร้างตารางผลคูณด้วยลูปซ้อน | [09 — Number table](screenshots/09-ws09.png) |
| WS10 | เมนูหลัก ตัวเลือกผิด และออกจากโปรแกรม | [10 — Main menu](screenshots/10-ws10-menu.png) |
| WS10 | ตัดเกรดรายบุคคลและตรวจคะแนน | [11 — Individual grade](screenshots/11-ws10-grade.png) |
| WS10 | สรุปคะแนนกลุ่มและให้ป้อนคะแนนเดิมใหม่เมื่อข้อมูลผิด | [12 — Class summary](screenshots/12-ws10-summary.png) |
| WS10 | สร้างตารางผลคูณและตรวจขนาด | [13 — Number table](screenshots/13-ws10-table.png) |
| WS10 | ค้นหา ID และแสดง ID เลขคี่ | [14 — Search and odd IDs](screenshots/14-ws10-search.png) |
| WS10 | ทดสอบทุกเมนูต่อเนื่องในโปรแกรมเดียว | [15 — End-to-end](screenshots/15-ws10-end-to-end.png) |

ภาพแสดงคำสั่งและผลจากการรันโปรแกรมจริงพร้อมข้อมูลที่ป้อน โดยเก็บภาพจากหน้าที่จัดบันทึกการรันให้อ่านง่าย ภาพ WS08 และ WS09 มีการทดลองเปลี่ยนค่าเป้าหมายและขนาดตารางตามโจทย์

ตัวอย่าง WS10 เมื่อรับคะแนน 80, 49 และ 70 ได้คะแนนรวม 199 ค่าเฉลี่ย 66.33 ผ่าน 2 คน และไม่ผ่าน 1 คน
