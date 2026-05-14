<template>
  <AppShell>
    <view class="page audit-page">
      <view class="audit-card audit-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">原料审核信息</view>
          <view class="toolbar-title__sub">管理员对原料批次进行审核处理</view>
        </view>
      </view>

      <view class="audit-card audit-card--table">
        <view class="table-panel">
          <view class="table-head admin-audit-table">
            <view>序号</view>
            <view>批次号</view>
            <view>原料名称</view>
            <view>供应商账号</view>
            <view>原料状态</view>
            <view>审核状态</view>
            <view class="admin-audit-table__ops-head">操作</view>
          </view>

          <view v-if="items.length === 0" class="table-row admin-audit-table">
            <view>-</view>
            <view class="table-cell--strong">暂无待审核原料</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view
            v-for="(item, index) in items"
            :key="item.rawMaterialBatchId"
            class="table-row admin-audit-table"
          >
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.batchNumber }}</view>
            <view>{{ item.name }}</view>
            <view>{{ item.supplierAccount }}</view>
            <view>{{ getRawMaterialStatusText(item.status) }}</view>
            <view>{{ getAuditStatusText(item.auditStatus) }}</view>
            <view class="table-ops audit-ops">
              <button class="table-op-btn" @click="goDetail(item.rawMaterialBatchId)">
                查看
              </button>
              <button class="table-op-btn table-op-btn--approve" @click="review(item.rawMaterialBatchId, 2)">
                通过
              </button>
              <button class="table-op-btn table-op-btn--reject" @click="review(item.rawMaterialBatchId, 3)">
                不通过
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const items = ref([])

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/admin/raw-material-audits' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载审核列表失败', icon: 'none' })
  }
}

async function review(id, status) {
  try {
    await request({
      url: `/admin/raw-material-audits/${id}/review`,
      method: 'POST',
      data: {
        status,
        reviewComment: status === 2 ? '审核通过' : '请补充或修正原料信息'
      }
    })
    uni.showToast({ title: '处理成功', icon: 'success' })
    loadData()
  } catch (error) {
    uni.showToast({ title: error?.message || '处理失败', icon: 'none' })
  }
}

function goDetail(id) {
  uni.navigateTo({ url: `/pages/admin/raw-material-detail?id=${id}&source=audits` })
}

function getAuditStatusText(value) {
  const map = { 1: '待审核', 2: '已通过', 3: '已驳回' }
  return map[value] || '-'
}
</script>

<style lang="scss">
.audit-page {
  padding: 12rpx 0 40rpx;
}

.audit-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.audit-card--toolbar {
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

.audit-card--table {
  margin-top: 24rpx;
  overflow: hidden;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.admin-audit-table {
  grid-template-columns: 0.5fr 1.3fr 1.1fr 1.1fr 0.9fr 0.9fr 1.2fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.table-row {
  min-height: 100rpx;
}

.audit-ops {
  justify-content: center;
  gap: 10rpx;
  flex-wrap: nowrap;
  width: fit-content;
  justify-self: center;
}

.table-op-btn {
  min-width: 96rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  border-radius: 12rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.table-op-btn--approve {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

.table-op-btn--reject {
  border-color: #d4d4d8;
  background: #ffffff;
  color: #3f3f46;
}

.admin-audit-table__ops-head {
  justify-self: center;
  transform: translateX(10rpx);
}

@media screen and (max-width: 960px) {
  .audit-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .audit-card--table {
    overflow-x: auto;
  }

  .admin-audit-table {
    min-width: 980rpx;
  }
}
</style>
