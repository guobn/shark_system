<script>
export default {
  onLaunch() {
    console.log('基于区块链的预制菜溯源系统已启动')
  }
}
</script>

<style lang="scss">
:root {
  --pf-bg: #eef1ec;
  --pf-bg-soft: #f8f4ea;
  --pf-surface: #ffffff;
  --pf-surface-alt: #f5f7f2;
  --pf-border: #cfd7cb;
  --pf-border-strong: #9cad99;
  --pf-text: #1d2a22;
  --pf-text-soft: #5d6b63;
  --pf-primary: #355f4a;
  --pf-primary-deep: #244234;
  --pf-accent: #b57832;
  --pf-danger: #9a3f33;
  --pf-shadow: 0 18rpx 40rpx rgba(45, 64, 52, 0.08);
}

page {
  background:
    linear-gradient(180deg, rgba(236, 240, 233, 0.96), rgba(248, 244, 234, 0.92)),
    repeating-linear-gradient(
      90deg,
      rgba(53, 95, 74, 0.02) 0,
      rgba(53, 95, 74, 0.02) 2rpx,
      transparent 2rpx,
      transparent 32rpx
    );
  color: var(--pf-text);
  font-family: "Microsoft YaHei UI", "PingFang SC", "Noto Sans SC", sans-serif;
}

button {
  border-radius: 0;
}

.page {
  min-height: 100vh;
  padding: 28rpx;
  box-sizing: border-box;
}

.auth-page {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 40rpx 28rpx;
  background:
    radial-gradient(circle at top left, rgba(181, 120, 50, 0.14), transparent 28%),
    radial-gradient(circle at right center, rgba(53, 95, 74, 0.16), transparent 30%),
    linear-gradient(135deg, #e8ede5 0%, #f7f0e2 100%);
}

.auth-panel,
.panel,
.card,
.query-card {
  background: var(--pf-surface);
  border: 2rpx solid var(--pf-border);
  box-shadow: var(--pf-shadow);
}

.auth-panel {
  width: 100%;
  max-width: 760rpx;
  padding: 44rpx;
  position: relative;
}

.auth-panel::before,
.card::before,
.panel::before,
.query-card::before {
  content: '';
  display: block;
  width: 100%;
  height: 10rpx;
  background: linear-gradient(90deg, var(--pf-primary), var(--pf-accent));
  position: absolute;
  left: 0;
  top: 0;
}

.card,
.panel,
.query-card {
  position: relative;
  padding: 28rpx;
  margin-bottom: 22rpx;
}

.page-title,
.title,
.section-title,
.card-title {
  color: var(--pf-text);
  font-weight: 700;
  letter-spacing: 1rpx;
}

.page-title,
.title {
  font-size: 42rpx;
  margin-bottom: 12rpx;
}

.section-title,
.card-title {
  font-size: 30rpx;
  margin-bottom: 16rpx;
}

.page-subtitle,
.subtitle,
.tip,
.empty {
  color: var(--pf-text-soft);
  font-size: 24rpx;
  line-height: 1.7;
}

.hero-tag {
  display: inline-block;
  margin-bottom: 14rpx;
  padding: 8rpx 14rpx;
  border: 2rpx solid var(--pf-border-strong);
  background: var(--pf-surface-alt);
  color: var(--pf-primary-deep);
  font-size: 22rpx;
  font-weight: 700;
}

.form-grid {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  gap: 0;
}

.form-item {
  width: 48%;
  margin-bottom: 20rpx;
}

.form-item.wide {
  width: 100%;
}

.label {
  display: block;
  margin-bottom: 10rpx;
  color: var(--pf-text);
  font-size: 24rpx;
  font-weight: 700;
}

.input,
.textarea {
  width: 100%;
  box-sizing: border-box;
  border: 2rpx solid var(--pf-border);
  background: linear-gradient(180deg, #fcfdfb 0%, #f4f7f1 100%);
  color: var(--pf-text);
}

.input {
  height: 84rpx;
  padding: 0 20rpx;
}

.textarea {
  min-height: 160rpx;
  padding: 20rpx;
}

.picker-value {
  display: flex;
  align-items: center;
}

.toolbar {
  display: flex;
  gap: 16rpx;
  margin-bottom: 20rpx;
  align-items: center;
}

.btn-primary,
.submit-button,
.action-btn,
.query-btn,
.create-btn,
.approve-btn,
.buy-btn {
  background: var(--pf-primary);
  color: #fff;
  border-radius: 0;
}

.btn-secondary,
.search-btn,
.ship-btn,
.plain-button {
  background: var(--pf-accent);
  color: #fff;
  border-radius: 0;
}

.btn-danger,
.reject-btn,
.logout-button {
  background: var(--pf-danger);
  color: #fff;
  border-radius: 0;
}

.receive-btn,
.confirm-btn,
.append-btn {
  background: #576f43;
  color: #fff;
  border-radius: 0;
}

.row,
.meta,
.list-item {
  font-size: 24rpx;
  line-height: 1.75;
  color: var(--pf-text-soft);
  word-break: break-all;
}

.strong-text,
.batch {
  font-size: 30rpx;
  font-weight: 700;
  color: var(--pf-text);
}

.status-badge {
  padding: 6rpx 14rpx;
  border: 2rpx solid var(--pf-border-strong);
  background: var(--pf-surface-alt);
  color: var(--pf-primary-deep);
  font-size: 22rpx;
  font-weight: 700;
}

.card-header,
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 16rpx;
  margin-bottom: 14rpx;
}

.sub-card,
.timeline-item,
.process-panel,
.ship-panel {
  margin-top: 16rpx;
  padding-top: 16rpx;
  border-top: 2rpx dashed var(--pf-border);
}

.action-row {
  margin-top: 18rpx;
  color: var(--pf-primary);
  text-align: center;
  font-size: 24rpx;
  font-weight: 700;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12rpx 20rpx;
}

.app-shell {
  min-height: 100vh;
  background: #e9e4e2;
}

.app-shell__main {
  display: flex;
  min-height: 100vh;
}

.app-shell__sidebar {
  width: 250rpx;
  padding: 28rpx 18rpx;
  background: #1f1f1f;
  box-sizing: border-box;
  color: #fff;
}

.app-shell__profile {
  display: flex;
  align-items: center;
  gap: 16rpx;
  margin-bottom: 32rpx;
  padding: 10rpx 8rpx 20rpx;
}

.app-shell__avatar {
  width: 68rpx;
  height: 68rpx;
  border-radius: 50%;
  background: linear-gradient(180deg, #fffaf2 0%, #f0dbc6 100%);
  color: #ef6b2d;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 30rpx;
  font-weight: 700;
}

.app-shell__profile-name {
  font-size: 28rpx;
  font-weight: 700;
}

.app-shell__profile-role {
  margin-top: 6rpx;
  font-size: 22rpx;
  color: rgba(255, 255, 255, 0.72);
}

.app-shell__nav-item {
  display: flex;
  align-items: center;
  gap: 14rpx;
  margin-bottom: 16rpx;
  padding: 20rpx 18rpx;
  border-radius: 18rpx;
  color: rgba(255, 255, 255, 0.86);
  font-size: 24rpx;
  font-weight: 700;
}

.app-shell__nav-icon {
  width: 30rpx;
  text-align: center;
  font-size: 24rpx;
}

.app-shell__nav-label {
  flex: 1;
}

.app-shell__nav-item--active {
  background: #fff;
  color: #ef6b2d;
  box-shadow: 0 12rpx 24rpx rgba(0, 0, 0, 0.16);
}

.app-shell__content {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  padding: 18rpx 22rpx 0;
}

.app-shell__header-wrap {
  padding-bottom: 18rpx;
}

.app-shell__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24rpx;
  padding: 22rpx 28rpx;
  background: #fff;
  border-radius: 18rpx;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.06);
}

.app-shell__system {
  color: #ef6b2d;
  font-size: 34rpx;
  font-weight: 700;
}

.app-shell__header-actions {
  display: flex;
  align-items: center;
  gap: 18rpx;
  flex-wrap: wrap;
}

.app-shell__header-link {
  color: #666;
  font-size: 24rpx;
}

.app-shell__header-link--danger {
  color: #ef6b2d;
  font-weight: 700;
}

.app-shell__workspace {
  flex: 1;
  min-height: 0;
}

.app-shell__footer {
  padding: 16rpx 10rpx 20rpx;
  color: #82756e;
  font-size: 22rpx;
  text-align: center;
}

.app-shell .page {
  min-height: auto;
  padding: 0;
}

.app-shell .card,
.app-shell .panel,
.app-shell .query-card {
  border-radius: 18rpx;
  border: none;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.06);
  padding: 24rpx;
}

.app-shell .card::before,
.app-shell .panel::before,
.app-shell .query-card::before {
  display: none;
}

.app-shell .hero-tag {
  display: none;
}

.app-shell .page-subtitle,
.app-shell .tip {
  display: none;
}

.app-shell .page-title {
  margin-bottom: 0;
  color: #27201d;
  font-size: 30rpx;
}

.app-shell .card:first-child {
  background: transparent;
  box-shadow: none;
  padding: 6rpx 0 10rpx;
  margin-bottom: 8rpx;
}

.table-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 18rpx;
  margin-bottom: 20rpx;
}

.table-filters {
  display: flex;
  align-items: center;
  gap: 14rpx;
  flex-wrap: wrap;
}

.table-label {
  color: #4f4340;
  font-size: 24rpx;
  font-weight: 700;
}

.table-input {
  width: 240rpx;
  height: 74rpx;
  padding: 0 18rpx;
  border: 2rpx solid #ebe4e1;
  border-radius: 8rpx;
  background: #fff;
  box-sizing: border-box;
}

.table-action-group {
  display: flex;
  align-items: center;
  gap: 12rpx;
}

.table-btn {
  min-width: 110rpx;
  height: 74rpx;
  padding: 0 24rpx;
  border-radius: 10rpx;
  font-size: 24rpx;
  font-weight: 700;
  line-height: 74rpx;
  text-align: center;
  box-sizing: border-box;
}

.table-btn--primary {
  background: #ef6b2d;
  color: #fff;
}

.table-btn--ghost {
  background: #fff;
  border: 2rpx solid #dad4d0;
  color: #5c514c;
}

.table-panel {
  background: #fff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.06);
  overflow: hidden;
}

.table-head,
.table-row {
  display: grid;
  align-items: center;
  gap: 16rpx;
  padding: 22rpx 18rpx;
}

.table-head {
  color: #3d3532;
  font-size: 23rpx;
  font-weight: 700;
  border-bottom: 2rpx solid #f0ece9;
}

.table-row {
  color: #5c524d;
  font-size: 23rpx;
  border-bottom: 2rpx solid #f5f0ed;
}

.table-row:last-child {
  border-bottom: none;
}

.table-cell--strong {
  color: #231d1a;
  font-weight: 700;
}

.table-ops {
  display: flex;
  align-items: center;
  gap: 10rpx;
  flex-wrap: wrap;
}

.table-op-btn {
  min-width: 96rpx;
  height: 58rpx;
  padding: 0 18rpx;
  border-radius: 10rpx;
  background: #fff;
  border: 2rpx solid #cfc6c1;
  color: #2c2522;
  font-size: 22rpx;
  line-height: 58rpx;
  text-align: center;
  box-sizing: border-box;
}

.table-pagination {
  display: flex;
  justify-content: center;
  margin-top: 28rpx;
}

.table-pagination-inner {
  display: inline-flex;
  align-items: center;
  gap: 24rpx;
  padding: 16rpx 34rpx;
  background: #fff;
  border-radius: 999rpx;
  box-shadow: 0 10rpx 24rpx rgba(74, 57, 47, 0.08);
  color: #7f746d;
  font-size: 24rpx;
}

.table-pagination-current {
  color: #ef6b2d;
  font-weight: 700;
}
</style>
