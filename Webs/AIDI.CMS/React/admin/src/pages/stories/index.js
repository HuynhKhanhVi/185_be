import React, { Component } from 'react';

import './index.css';
import { Link } from 'react-router-dom';
import { linkConstants } from '../../constants/routeContants';

class StoryPage extends Component {
    render() {
        return (
            <div className='story-page'>
                <h3 className='story-page-title'>Truyện</h3>
                <div className='story-page-header'>
                    <Link className='story-page-header-add' to={linkConstants.addstory}><i class="fa-solid fa-plus"></i> Thêm</Link>
                </div>
                <table className='story-page-list' cellSpacing={0} cellPadding={0}>
                    <thead className='story-page-list-header'>
                        <tr className='story-page-list-header-row'>
                            <th className='story-page-list-header-row-column'>
                                Hình ảnh
                            </th>
                            <th className='story-page-list-header-row-column'>
                                Thứ tự sắp xếp
                            </th>
                            <th className='story-page-list-header-row-column'>
                                Hiển thị
                            </th>
                            <th className='story-page-list-header-row-column'>
                                Thao tác
                            </th>
                        </tr>
                    </thead>
                    <tbody className='story-page-list-body'>
                        <tr className='story-page-list-body-row'>
                            <td className='story-page-list-body-row-column'>
                                <img className='story-page-list-body-row-column-thumbnail' src='https://wallpaperswide.com/download/beautiful-wallpaper-1920x1080.jpg' />
                            </td>
                            <td className='story-page-list-body-row-column'>
                                1
                            </td>
                            <td className='story-page-list-body-row-column story-page-list-body-row-column-isshow'>
                                Hiển thị
                            </td>
                            <td className='story-page-list-body-row-column story-page-list-body-row-column'>
                                <a className='story-page-list-body-row-column-edit' href='#'><i class="fa-solid fa-pen-to-square"></i></a>
                                <a className='story-page-list-body-row-column-delete' href='#'><i class="fa-solid fa-trash"></i></a>
                            </td>
                        </tr>
                        <tr className='story-page-list-body-row'>
                            <td className='story-page-list-body-row-column'>
                                <img className='story-page-list-body-row-column-thumbnail' src='https://wallpaperswide.com/download/beautiful-wallpaper-1920x1080.jpg' />
                            </td>
                            <td className='story-page-list-body-row-column'>
                                1
                            </td>
                            <td className='story-page-list-body-row-column story-page-list-body-row-column-isshow'>
                                Hiển thị
                            </td>
                            <td className='story-page-list-body-row-column story-page-list-body-row-column'>
                                <a className='story-page-list-body-row-column-edit' href='#'><i class="fa-solid fa-pen-to-square"></i></a>
                                <a className='story-page-list-body-row-column-delete' href='#'><i class="fa-solid fa-trash"></i></a>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div className='story-page-pagination'>
                    <ul className='story-page-pagination-list'>
                        <li className='story-page-pagination-list-item'>
                            <a href='#' className='story-page-pagination-list-item-previous'>
                                <i class="fa-solid fa-chevron-left"></i>
                            </a>
                        </li>
                        <li className='story-page-pagination-list-item'>
                            <a className='story-page-pagination-list-item-link' href='#'>1</a>
                        </li>
                        <li className='story-page-pagination-list-item'>
                            <a className='story-page-pagination-list-item-link' href='#'>2</a>
                        </li>
                        <li className='story-page-pagination-list-item'>
                            <a className='story-page-pagination-list-item-link' href='#'>3</a>
                        </li>
                        <li className='story-page-pagination-list-item'>
                            <a className='story-page-pagination-list-item-next' href='#'>
                                <i class="fa-solid fa-chevron-right"></i>
                            </a>
                        </li>
                    </ul>
                </div>
            </div>
        );
    }
}

export default StoryPage;