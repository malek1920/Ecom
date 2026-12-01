export interface Category { id: number; name: string; description: string }
export interface Product {
  id: number; name: string; description: string; categoryName: string; categoryId: number;
  newPrice: number; oldPrice: number; rating: number; photos: { imageName: string }[];
}
export interface Page<T> { pageNumber: number; pageSize: number; totalCount: number; data: T[] }
export interface Session { name: string | null; isAdmin: boolean }
export interface Review { userName: string; stars: number; content: string; reviewTime: string }
export interface BasketItem {
  id: number; name: string; description: string; image: string; qunatity: number; price: number; category: string;
}
export interface Basket { id: string | null; basketItems: BasketItem[] }
export interface Address { firstName: string; lastName: string; city: string; zipCode: string; street: string; state: string }
export interface Delivery { id: number; name: string; price: number; deliveryTime: string }
export interface Order {
  id: number; subTotal: number; total: number; orderDate: string; status: string; deliveryMethod: string;
  shippingAddress: Address; orderItems: { productItemId: number; productName: string; mainImage: string; price: number; quntity: number }[];
}
