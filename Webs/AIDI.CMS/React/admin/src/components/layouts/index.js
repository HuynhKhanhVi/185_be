import React, { Component } from 'react';
import { Outlet, NavLink, useLocation } from 'react-router-dom';

import './index.css';
import { linkConstants } from '../../constants/routeContants';

class LayoutComponent extends Component {
    render() {
        return (
            <div className="layout">
                <div className="layout-page">
                    <div className="layout-page-navigation">
                        <h3 className='layout-page-navigation-title'>
                            <NavLink className='layout-page-navigation-title-link' to={linkConstants.dashboard}>Quản lý truyện</NavLink>
                        </h3>
                        <div className='layout-page-navigation-account'>
                            <p className='layout-page-navigation-account-label'>Tài khoản:</p>
                            <p className='layout-page-navigation-account-value'>lonexone <a className='layout-page-navigation-account-value-logout' href='#'><i class="fa-solid fa-right-from-bracket"></i></a></p>
                        </div>
                        <div className='layout-page-navigation-line'></div>
                        <nav className="layout-page-navigation-menu">
                            <ul className="layout-page-navigation-menu-list">
                                <li className="layout-page-navigation-menu-list-item">
                                    <a className="layout-page-navigation-menu-list-item-link layout-page-navigation-menu-list-item-link-header" href="#"><span><i class="fa-solid fa-database"></i> Dữ liệu</span> <i class="fa-solid fa-caret-down"></i></a>
                                    <ul className="layout-page-navigation-menu-list-2">
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.banner}>Banner</NavLink>
                                        </li>
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.package}>Gói cước</NavLink>
                                        </li>
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.category}>Danh mục</NavLink>
                                        </li>
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.story}>Truyện</NavLink>
                                        </li>
                                    </ul>
                                </li>
                                <li className="layout-page-navigation-menu-list-item">
                                    <a className="layout-page-navigation-menu-list-item-link layout-page-navigation-menu-list-item-link-header" href="#"><span><i class="fa-solid fa-gear"></i> Hệ thống</span> <i class="fa-solid fa-caret-down"></i></a>
                                    <ul className="layout-page-navigation-menu-list-2">
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.user}>Người dùng</NavLink>
                                        </li>
                                        <li className="layout-page-navigation-menu-list-item">
                                            <NavLink className={({ isActive }) => isActive ? 'layout-page-navigation-menu-list-item-link active' : 'layout-page-navigation-menu-list-item-link'} to={linkConstants.config}>Cấu hình</NavLink>
                                        </li>
                                    </ul>
                                </li>
                            </ul>
                        </nav>
                    </div>
                    <div className='layout-page-body'>
                        <Outlet />
                    </div>
                </div>
            </div>
        );
    }
}

const LayoutComponentHook = () => {
    const location = useLocation();

    return <LayoutComponent location={location} />;
}

export default LayoutComponentHook;