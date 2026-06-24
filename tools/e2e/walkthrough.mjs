import { chromium } from 'playwright';
import { mkdirSync } from 'fs';

const APP = 'http://localhost:5056';
const API = 'http://localhost:5298';
const OUT = 'screenshots';
mkdirSync(OUT, { recursive: true });

const log = (m) => console.log(`[walkthrough] ${m}`);

// --- Pull a couple of real ids from the API for deep links ---
async function api(path, opts = {}) {
  const res = await fetch(API + path, opts);
  if (!res.ok) throw new Error(`${path} -> ${res.status}`);
  return res.json();
}

const auth = await api('/api/auth/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email: 'admin@college.local', password: 'Admin@12345' }),
});
const H = { Authorization: `Bearer ${auth.accessToken}` };
const students = await api('/api/students?search=ADM-100', { headers: H });
const studentId = students.items[0]?.id;
log(`student id for deep links: ${studentId}`);

const browser = await chromium.launch();
const context = await browser.newContext({ viewport: { width: 1366, height: 900 } });
const page = await context.newPage();
page.setDefaultTimeout(30000);

async function shot(name) {
  await page.waitForTimeout(700); // let Blazor render
  await page.screenshot({ path: `${OUT}/${name}.png`, fullPage: true });
  log(`captured ${name}`);
}

try {
  // 1. Login page
  log('opening app (expect redirect to login)…');
  await page.goto(APP, { waitUntil: 'networkidle' });
  await page.waitForSelector('input[type="password"]', { timeout: 60000 });
  await shot('01-login');

  // 2. Sign in as admin
  await page.fill('input[autocomplete="username"]', 'admin@college.local');
  await page.fill('input[type="password"]', 'Admin@12345');
  await page.click('button:has-text("Sign in")');
  await page.waitForSelector('h1:has-text("Dashboard")', { timeout: 30000 });
  await shot('02-dashboard');

  // helper to navigate within the SPA via direct URL (token persists in localStorage)
  async function go(path, waitText) {
    await page.goto(APP + path, { waitUntil: 'networkidle' });
    if (waitText) await page.waitForSelector(`h1:has-text("${waitText}")`, { timeout: 30000 });
  }

  await go('/courses', 'Courses');         await shot('03-courses');
  await go('/students', 'Students');       await shot('04-students');

  if (studentId) {
    await go(`/students/${studentId}/fees`); await page.waitForTimeout(1500); await shot('05-student-fees');
    await go(`/students/${studentId}/attendance`); await page.waitForTimeout(1500); await shot('06-student-attendance');
  }

  await go('/attendance', 'Attendance');
  await page.click('button:has-text("Load roster")').catch(() => {});
  await page.waitForTimeout(1500);
  await shot('07-attendance-roster');

  await go('/employees', 'Employees');     await shot('08-employees');
  await go('/fee-categories', 'Fee categories'); await shot('09-fee-categories');
  await go('/notifications', 'Notifications'); await page.waitForTimeout(1000); await shot('10-notifications');

  log('DONE — all screenshots captured');
} catch (err) {
  log(`ERROR: ${err.message}`);
  await page.screenshot({ path: `${OUT}/error.png`, fullPage: true }).catch(() => {});
  process.exitCode = 1;
} finally {
  await browser.close();
}
