<template>
  <AppShell>
    <view class="page raw-list-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-top">
          <view class="toolbar-title">
            <view class="toolbar-title__main">原料台帐信息</view>
            <view class="toolbar-title__sub">查看原料批次基础信息，并可继续追加原料信息或查看详情。</view>
          </view>
        </view>

        <view class="toolbar-panel">
          <view class="toolbar-filter">
            <view class="toolbar-label">原料检索</view>
            <input
              v-model="query.keyword"
              class="toolbar-input"
              placeholder="批次号 / 原料名称 / 品种 / 状态"
            />
          </view>
          <view class="toolbar-actions">
            <button class="toolbar-btn toolbar-btn--primary" @click="applyQuery">查询</button>
            <button class="toolbar-btn toolbar-btn--ghost" @click="clearQuery">清空</button>
          </view>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">原料批次列表</view>
        <view class="table-panel">
          <view class="table-head admin-raw-table">
            <view>序号</view>
            <view>批次号</view>
            <view>原料名称</view>
            <view>品种</view>
            <view>类别</view>
            <view>供应商账号</view>
            <view>当前数量</view>
            <view>入库日期</view>
            <view>状态</view>
            <view class="admin-raw-table__ops-head">操作</view>
          </view>

          <view v-if="displayItems.length === 0" class="table-row admin-raw-table">
            <view>-</view>
            <view class="table-cell--strong">暂无数据</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="(item, index) in displayItems" :key="item.id" class="table-row admin-raw-table">
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view>{{ item.name }}</view>
            <view>{{ item.variety }}</view>
            <view>{{ item.category }}</view>
            <view>{{ item.supplierAccount }}</view>
            <view>{{ item.currentQuantity }}</view>
            <view>{{ formatDate(item.inboundDate) }}</view>
            <view>{{ getRawMaterialStatusText(item.status) }}</view>
            <view class="table-ops">
              <button class="table-op-btn" @click="goDetail(item.id)">查看</button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, reactive, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const items = ref([])
const query = reactive({ keyword: '' })
const appliedKeyword = ref('')

const displayItems = computed(() => {
  const keyword = appliedKeyword.value.trim().toLowerCase()
  if (!keyword) {
    return items.value
  }

  return items.value.filter((item) =>
    String(item.batchNumber || '').toLowerCase().includes(keyword) ||
    String(item.name || '').toLowerCase().includes(keyword) ||
    String(item.variety || '').toLowerCase().includes(keyword) ||
    String(item.category || '').toLowerCase().includes(keyword) ||
    String(getRawMaterialStatusText(item.status) || '').toLowerCase().includes(keyword))
})

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = (await request({ url: '/admin/raw-materials' })) || []
  } catch (error) {
    uni.showToast({ title: error?.message || '加载原料列表失败', icon: 'none' })
  }
}

function applyQuery() {
  appliedKeyword.value = query.keyword
}

function clearQuery() {
  query.keyword = ''
  appliedKeyword.value = ''
}

function goDetail(id) {
  uni.navigateTo({ url: `/pages/admin/raw-material-detail?id=${id}&source=list` })
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}
</script>

<style lang="scss">
.raw-list-page {
  padding: 12rpx 0 40rpx;
}

.business-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.business-card + .business-card {
  margin-top: 24rpx;
}

.business-card--toolbar {
  padding: 42rpx 46rpx 36rpx;
}

.toolbar-title__main {
  color: #18181b;
  font-size: 38rpx;
  font-weight: 700;
}

.toolbar-title__sub {
  margin-top: 10rpx;
  color: #71717a;
  font-size: 24rpx;
}

.toolbar-panel {
  margin-top: 34rpx;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24rpx;
}

.toolbar-filter {
  flex: 1;
  min-width: 0;
}

.toolbar-label {
  margin-bottom: 14rpx;
  color: #3f3f46;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-input {
  width: 100%;
  height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.toolbar-actions {
  display: flex;
  align-items: center;
  gap: 16rpx;
  flex-wrap: wrap;
}

.toolbar-btn {
  min-width: 148rpx;
  height: 76rpx;
  line-height: 76rpx;
  padding: 0 24rpx;
  border-radius: 10rpx;
  font-size: 28rpx;
  font-weight: 600;
}

.toolbar-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.toolbar-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.section-title {
  padding: 0 36rpx 26rpx;
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.admin-raw-table {
  grid-template-columns: 0.5fr 1.3fr 1fr 0.9fr 0.9fr 1.1fr 0.8fr 1fr 0.9fr 0.8fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.admin-raw-table__ops-head {
  justify-self: center;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .toolbar-panel {
    flex-direction: column;
    align-items: stretch;
  }

  .toolbar-actions {
    width: 100%;
  }

  .toolbar-btn {
    flex: 1;
    min-width: 0;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .admin-raw-table {
    min-width: 1420rpx;
  }
}
</style>
