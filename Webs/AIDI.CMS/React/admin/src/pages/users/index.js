import React, { Component } from 'react';

import './index.css';
import { Link } from 'react-router-dom';
import { linkConstants } from '../../constants/routeContants';

class UserPage extends Component {
    render() {
        return (
            <div className='user-page'>
                <h3 className='user-page-title'>Người dùng</h3>
                <table className='user-page-list' cellSpacing={0} cellPadding={0}>
                    <thead className='user-page-list-header'>
                        <tr className='user-page-list-header-row'>
                            <th className='user-page-list-header-row-column'>
                                Tên tài khoản
                            </th>
                            <th className='user-page-list-header-row-column'>
                                Ngày tạo
                            </th>
                            <th className='user-page-list-header-row-column'>
                                Ngày vào gần nhất
                            </th>
                            <th className='user-page-list-header-row-column'>
                                Khóa
                            </th>
                            <th className='user-page-list-header-row-column'>
                                Truyện đang xem
                            </th>
                            <th className='user-page-list-header-row-column'>
                                Thao tác
                            </th>
                        </tr>
                    </thead>
                    <tbody className='user-page-list-body'>
                        <tr className='user-page-list-body-row'>
                            <td className='user-page-list-body-row-column'>
                                taikhoan1
                            </td>
                            <td className='user-page-list-body-row-column'>
                                14-03-2024 21:51
                            </td>
                            <td className='user-page-list-body-row-column'>
                                14-03-2024 21:51
                            </td>
                            <td className='user-page-list-body-row-column user-page-list-body-row-column-isshow'>
                                Không
                            </td>
                            <td className='user-page-list-body-row-column'>
                                <p>Lục Ba</p>
                                <p>Chương 1</p>
                            </td>
                            <td className='user-page-list-body-row-column user-page-list-body-row-column'>
                                <Link className='user-page-list-body-row-column-view' to={linkConstants.viewUser}>
                                    <i class="fa-solid fa-eye"></i>
                                </Link>
                            </td>
                        </tr>
                        <tr className='user-page-list-body-row'>
                            <td className='user-page-list-body-row-column'>
                                taikhoan2
                            </td>
                            <td className='user-page-list-body-row-column'>
                                14-03-2024 21:51
                            </td>
                            <td className='user-page-list-body-row-column'>
                                14-03-2024 21:51
                            </td>
                            <td className='user-page-list-body-row-column user-page-list-body-row-column-isshow inactive'>
                                Có
                            </td>
                            <td className='user-page-list-body-row-column'>
                                <p>Ba Bình</p>
                                <p>Chương 10</p>
                            </td>
                            <td className='user-page-list-body-row-column user-page-list-body-row-column'>
                                <Link className='user-page-list-body-row-column-view' to={linkConstants.viewUser}>
                                    <i class="fa-solid fa-eye"></i>
                                </Link>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div className='user-page-pagination'>
                    <ul className='user-page-pagination-list'>
                        <li className='user-page-pagination-list-item'>
                            <a href='#' className='user-page-pagination-list-item-previous'>
                                <i class="fa-solid fa-chevron-left"></i>
                            </a>
                        </li>
                        <li className='user-page-pagination-list-item'>
                            <a className='user-page-pagination-list-item-link' href='#'>1</a>
                        </li>
                        <li className='user-page-pagination-list-item'>
                            <a className='user-page-pagination-list-item-link' href='#'>2</a>
                        </li>
                        <li className='user-page-pagination-list-item'>
                            <a className='user-page-pagination-list-item-link' href='#'>3</a>
                        </li>
                        <li className='user-page-pagination-list-item'>
                            <a className='user-page-pagination-list-item-next' href='#'>
                                <i class="fa-solid fa-chevron-right"></i>
                            </a>
                        </li>
                    </ul>
                </div>
            </div>
        );
    }
}

export default UserPage;