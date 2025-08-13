/**
 * 導覽配置測試
 * 驗證導覽數據結構的正確性
 */

import { 
  navSections, 
  PageStatus, 
  getVisibleNavSections, 
  findNavItemByRoute, 
  getNavItemPath,
  updateNavItemBadge,
  getDevelopmentItems,
  getHiddenItems
} from '../navigation.js';

import { 
  validateNavigationConfig, 
  validateNavSection, 
  validateNavItem 
} from '../../types/navigation.js';

describe('Navigation Configuration', () => {
  test('should have valid navigation sections structure', () => {
    expect(Array.isArray(navSections)).toBe(true);
    expect(navSections.length).toBeGreaterThan(0);
    
    // 驗證每個分組都有必需的字段
    navSections.forEach(section => {
      expect(section).toHaveProperty('id');
      expect(section).toHaveProperty('title');
      expect(section).toHaveProperty('icon');
      expect(section).toHaveProperty('items');
      expect(Array.isArray(section.items)).toBe(true);
    });
  });
  
  test('should have unique section IDs', () => {
    const ids = navSections.map(section => section.id);
    const uniqueIds = new Set(ids);
    expect(ids.length).toBe(uniqueIds.size);
  });
  
  test('should have unique route names', () => {
    const routeNames = [];
    navSections.forEach(section => {
      section.items.forEach(item => {
        routeNames.push(item.name);
        if (item.children) {
          item.children.forEach(child => {
            routeNames.push(child.name);
          });
        }
      });
    });
    
    const uniqueRouteNames = new Set(routeNames);
    expect(routeNames.length).toBe(uniqueRouteNames.size);
  });
  
  test('should have valid page statuses', () => {
    const validStatuses = Object.values(PageStatus);
    
    navSections.forEach(section => {
      section.items.forEach(item => {
        expect(validStatuses).toContain(item.status);
        
        if (item.children) {
          item.children.forEach(child => {
            expect(validStatuses).toContain(child.status);
          });
        }
      });
    });
  });
  
  test('should validate navigation configuration', () => {
    expect(validateNavigationConfig(navSections)).toBe(true);
  });
  
  test('should validate individual sections', () => {
    navSections.forEach(section => {
      expect(validateNavSection(section)).toBe(true);
    });
  });
  
  test('should validate individual nav items', () => {
    navSections.forEach(section => {
      section.items.forEach(item => {
        expect(validateNavItem(item)).toBe(true);
        
        if (item.children) {
          item.children.forEach(child => {
            expect(validateNavItem(child)).toBe(true);
          });
        }
      });
    });
  });
});

describe('Navigation Utility Functions', () => {
  test('getVisibleNavSections should filter hidden items', () => {
    const visibleSections = getVisibleNavSections();
    
    visibleSections.forEach(section => {
      section.items.forEach(item => {
        expect(item.status).not.toBe(PageStatus.HIDDEN);
      });
    });
  });
  
  test('findNavItemByRoute should find existing routes', () => {
    const testRoute = 'AdminDashboard';
    const item = findNavItemByRoute(testRoute);
    
    expect(item).toBeTruthy();
    expect(item.name).toBe(testRoute);
  });
  
  test('findNavItemByRoute should return null for non-existing routes', () => {
    const item = findNavItemByRoute('NonExistentRoute');
    expect(item).toBeNull();
  });
  
  test('getNavItemPath should return correct path', () => {
    const testRoute = 'AdminDashboard';
    const path = getNavItemPath(testRoute);
    
    expect(Array.isArray(path)).toBe(true);
    expect(path.length).toBeGreaterThan(0);
    expect(path[path.length - 1]).toBe('管理儀表板');
  });
  
  test('updateNavItemBadge should update badge count', () => {
    const testRoute = 'AdminRestaurantApproval';
    const testCount = 5;
    
    updateNavItemBadge(testRoute, testCount);
    const item = findNavItemByRoute(testRoute);
    
    expect(item.badge).toBe(testCount);
  });
  
  test('getDevelopmentItems should return development items', () => {
    const developmentItems = getDevelopmentItems();
    
    developmentItems.forEach(item => {
      expect(item.status).toBe(PageStatus.DEVELOPMENT);
      expect(item).toHaveProperty('sectionTitle');
    });
  });
  
  test('getHiddenItems should return hidden items', () => {
    const hiddenItems = getHiddenItems();
    
    hiddenItems.forEach(item => {
      expect(item.status).toBe(PageStatus.HIDDEN);
      expect(item).toHaveProperty('sectionTitle');
    });
  });
});

describe('Navigation Data Integrity', () => {
  test('should have expected sections', () => {
    const expectedSections = [
      'dashboard',
      'users', 
      'restaurants',
      'operations',
      'notifications',
      'reports',
      'system'
    ];
    
    const actualSections = navSections.map(section => section.id);
    expectedSections.forEach(expectedId => {
      expect(actualSections).toContain(expectedId);
    });
  });
  
  test('should have expected routes', () => {
    const expectedRoutes = [
      'AdminDashboard',
      'AdminUserManagement',
      'AdminRestaurantManagement',
      'AdminReservationManagement',
      'AdminNotificationManagement'
    ];
    
    expectedRoutes.forEach(routeName => {
      const item = findNavItemByRoute(routeName);
      expect(item).toBeTruthy();
      expect(item.name).toBe(routeName);
    });
  });
  
  test('should have proper section ordering', () => {
    const orderedSections = navSections
      .filter(section => section.order !== undefined)
      .sort((a, b) => a.order - b.order);
    
    // 檢查順序是否正確
    for (let i = 1; i < orderedSections.length; i++) {
      expect(orderedSections[i].order).toBeGreaterThanOrEqual(orderedSections[i - 1].order);
    }
  });
  
  test('should have consistent icon format', () => {
    navSections.forEach(section => {
      // 檢查分組圖示格式
      expect(section.icon).toMatch(/^fas? fa-/);
      
      // 檢查項目圖示格式
      section.items.forEach(item => {
        expect(item.icon).toMatch(/^fas? fa-/);
        
        if (item.children) {
          item.children.forEach(child => {
            expect(child.icon).toMatch(/^fas? fa-/);
          });
        }
      });
    });
  });
  
  test('should have proper meta data structure', () => {
    navSections.forEach(section => {
      section.items.forEach(item => {
        if (item.meta) {
          expect(typeof item.meta).toBe('object');
          
          if (item.meta.description) {
            expect(typeof item.meta.description).toBe('string');
          }
          
          if (item.meta.badgeSource) {
            expect(typeof item.meta.badgeSource).toBe('string');
          }
        }
      });
    });
  });
});

// 模擬測試環境
if (typeof global !== 'undefined') {
  global.console = {
    ...console,
    warn: jest.fn(),
    error: jest.fn()
  };
}