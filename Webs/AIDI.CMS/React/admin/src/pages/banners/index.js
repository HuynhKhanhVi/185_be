import React, { Component } from 'react';

import './index.css';
import { Link } from 'react-router-dom';
import { linkConstants } from '../../constants/routeContants';

class BannerPage extends Component {
    render() {
        return (
            <div className='banner-page'>
                <h3 className='banner-page-title'>Banner</h3>
                <div className='banner-page-header'>
                    <Link className='banner-page-header-add' to={linkConstants.addBanner}><i class="fa-solid fa-plus"></i> Thêm</Link>
                </div>
                <table className='banner-page-list' cellSpacing={0} cellPadding={0}>
                    <thead className='banner-page-list-header'>
                        <tr className='banner-page-list-header-row'>
                            <th className='banner-page-list-header-row-column'>
                                Hình ảnh
                            </th>
                            <th className='banner-page-list-header-row-column'>
                                Thứ tự sắp xếp
                            </th>
                            <th className='banner-page-list-header-row-column'>
                                Hiển thị
                            </th>
                            <th className='banner-page-list-header-row-column'>
                                Thao tác
                            </th>
                        </tr>
                    </thead>
                    <tbody className='banner-page-list-body'>
                        <tr className='banner-page-list-body-row'>
                            <td className='banner-page-list-body-row-column'>
                                <img className='banner-page-list-body-row-column-thumbnail' src='https://wallpaperswide.com/download/beautiful-wallpaper-1920x1080.jpg' />
                            </td>
                            <td className='banner-page-list-body-row-column'>
                                1
                            </td>
                            <td className='banner-page-list-body-row-column banner-page-list-body-row-column-isshow'>
                                Hiển thị
                            </td>
                            <td className='banner-page-list-body-row-column banner-page-list-body-row-column'>
                                <a className='banner-page-list-body-row-column-edit' href='#'><i class="fa-solid fa-pen-to-square"></i></a>
                                <a className='banner-page-list-body-row-column-delete' href='#'><i class="fa-solid fa-trash"></i></a>
                            </td>
                        </tr>
                        <tr className='banner-page-list-body-row'>
                            <td className='banner-page-list-body-row-column'>
                                <img className='banner-page-list-body-row-column-thumbnail' src='https://wallpaperswide.com/download/beautiful-wallpaper-1920x1080.jpg' />
                            </td>
                            <td className='banner-page-list-body-row-column'>
                                1
                            </td>
                            <td className='banner-page-list-body-row-column banner-page-list-body-row-column-isshow'>
                                Hiển thị
                            </td>
                            <td className='banner-page-list-body-row-column banner-page-list-body-row-column'>
                                <a className='banner-page-list-body-row-column-edit' href='#'><i class="fa-solid fa-pen-to-square"></i></a>
                                <a className='banner-page-list-body-row-column-delete' href='#'><i class="fa-solid fa-trash"></i></a>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div className='banner-page-pagination'>
                    <ul className='banner-page-pagination-list'>
                        <li className='banner-page-pagination-list-item'>
                            <a href='#' className='banner-page-pagination-list-item-previous'>
                                <i class="fa-solid fa-chevron-left"></i>
                            </a>
                        </li>
                        <li className='banner-page-pagination-list-item'>
                            <a className='banner-page-pagination-list-item-link' href='#'>1</a>
                        </li>
                        <li className='banner-page-pagination-list-item'>
                            <a className='banner-page-pagination-list-item-link' href='#'>2</a>
                        </li>
                        <li className='banner-page-pagination-list-item'>
                            <a className='banner-page-pagination-list-item-link' href='#'>3</a>
                        </li>
                        <li className='banner-page-pagination-list-item'>
                            <a className='banner-page-pagination-list-item-next' href='#'>
                                <i class="fa-solid fa-chevron-right"></i>
                            </a>
                        </li>
                    </ul>
                </div>
            </div>
        );
    }
}

export default BannerPage;