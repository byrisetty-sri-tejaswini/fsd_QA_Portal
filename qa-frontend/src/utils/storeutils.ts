export function getTabId(): string {
    let tabId = sessionStorage.getItem('id');
    if (!tabId) {
        tabId = Date.now() + '-' + Math.random().toString(36).substr(2, 9);
        sessionStorage.setItem('id', tabId);
    }
    return tabId;
}
export function setTabStorage(key: string, value: any): void {
    const tabId = getTabId();
    localStorage.setItem(`${key}_${tabId}`, JSON.stringify(value));
}