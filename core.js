export const appRoot = document.getElementById('app');

export function $(id) {
  return document.getElementById(id);
}

const ACCOUNT_PREFIX = 'continental_account_';
const USERS_KEY = 'users';
const CURRENT_USER_KEY = 'currentUser';

function accountKey(email) {
  return `${ACCOUNT_PREFIX}${encodeURIComponent(email.toLowerCase())}`;
}

export function getAccount() {
  const user = getCurrentUser();
  if (!user || !user.email) return null;
  const raw = localStorage.getItem(accountKey(user.email));
  return raw ? JSON.parse(raw) : null;
}

export function saveAccount(data) {
  const user = getCurrentUser();
  if (!user || !user.email) return;
  localStorage.setItem(accountKey(user.email), JSON.stringify(data));
}

export function initAccountIfMissing() {
  const user = getCurrentUser();
  if (!user || !user.email) return;
  const key = accountKey(user.email);
  if (!localStorage.getItem(key)) {
    const starter = {
      balance: 100,
      debt: 30,
      transactions: [
        { type: 'withdrawal', amount: 5, description: 'Coffee Shop' },
        { type: 'deposit', amount: 80, description: 'Salary Deposit' },
        { type: 'withdrawal', amount: 20, description: 'Online Purchase' }
      ]
    };
    localStorage.setItem(key, JSON.stringify(starter));
  }
}

export function getCurrentUser() {
  return JSON.parse(localStorage.getItem(CURRENT_USER_KEY) || 'null');
}

export function setCurrentUser(user) {
  localStorage.setItem(CURRENT_USER_KEY, JSON.stringify(user));
}

export function clearCurrentUser() {
  localStorage.removeItem(CURRENT_USER_KEY);
}

export function isAuthenticated() {
  return !!getCurrentUser();
}

export function getFirstName() {
  const user = getCurrentUser();
  if (!user || !user.name) return 'Customer';
  return user.name.split(' ')[0];
}

export function getUsers() {
  return JSON.parse(localStorage.getItem(USERS_KEY)) || [];
}

export function saveUsers(users) {
  localStorage.setItem(USERS_KEY, JSON.stringify(users));
}
