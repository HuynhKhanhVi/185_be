import React, { Component } from 'react';

import './index.css';

class ViewUserPage extends Component {
    render() {
        return (
            <div className='view-user-page'>
                <h3 className='view-user-page-title'>Thông tin người dùng</h3>
                <div className='view-user-form'>
                    <div className='view-user-form-item'>
                        <label className='view-user-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Tài khoản</label>
                        <input className='view-user-form-item-input-number' type='text' readOnly disabled />
                    </div>
                    <div className='view-user-form-item'>
                        <label className='view-user-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Ngày tạo</label>
                        <input className='view-user-form-item-input-number' type='text' readOnly disabled />
                    </div>
                    <div className='view-user-form-item'>
                        <label className='view-user-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Ngày vào gần nhất</label>
                        <input className='view-user-form-item-input-number' type='text' readOnly disabled />
                    </div>
                    <div className='view-user-form-item'>
                        <label className='view-user-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Truyện đang xem</label>
                        <input className='view-user-form-item-input-number' type='text' readOnly disabled style={{
                            marginRight: '0.5rem'
                        }} />
                        <label className='view-user-form-item-label' style={{
                            marginRight: '0.5rem'
                        }}>Chương</label>
                        <input className='view-user-form-item-input-number' type='text' readOnly disabled />
                    </div>
                    <div className='view-user-form-item'>
                        <input className='view-user-form-item-checkbox' type='checkbox' readOnly disabled />
                        <label className='view-user-form-item-label' style={{
                            marginLeft: '0.5rem'
                        }}>Tình trạng tài khoản</label>
                    </div>
                    <div className='view-user-form-function'>
                        <a href='#' className='view-user-form-function-block-user' style={{
                            marginRight: '0.5rem'
                        }}>Khóa tài khoản</a>
                        <a href='#' className='view-user-form-function-unblock-user'>Mở tài khoản</a>
                    </div>
                </div>
            </div>
        );
    }
}

export default ViewUserPage;