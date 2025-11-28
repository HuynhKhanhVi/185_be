import React, { Component } from 'react';

import './index.css';
import { Link } from 'react-router-dom';
import { linkConstants } from '../../constants/routeContants';

class ConfigPage extends Component {
    render() {
        return (
            <div className='config-page'>
                <h3 className='config-page-title'>Cấu hình</h3>
                <h4 className='config-page-subtitle'>Cấu hình hỗ trợ</h4>
                <div className='config-page-support config-page-item'>
                    <div className='config-page-form'>
                        <div className='config-page-form-item'>
                            <label className='config-page-form-item-label' style={{
                                marginRight: '0.5rem'
                            }}>Email</label>
                            <input className='config-page-form-item-input-text' type='text' />
                        </div>
                        <div className='config-page-form-item'>
                            <label className='config-page-form-item-label' style={{
                                marginRight: '0.5rem'
                            }}>Zalo</label>
                            <input className='config-page-form-item-input-text' type='text' />
                        </div>
                        <div className='config-page-form-function'>
                            <a href='#' className='config-page-form-function-submit'>Cập nhật</a>
                        </div>
                    </div>
                </div>
                <h4 className='config-page-subtitle'>Cấu hình chính sách</h4>
                <div className='config-page-policy config-page-item'>
                    <div className='config-page-form'>
                        <div className='config-page-form-item'>
                            <label className='config-page-form-item-label'>Nội dung</label>
                            <textarea style={{
                                marginTop: '0.5rem'
                            }} className='config-page-form-item-input-textarea' rows={5}></textarea>
                        </div>
                        <div className='config-page-form-function'>
                            <a href='#' className='config-page-form-function-submit'>Cập nhật</a>
                        </div>
                    </div>
                </div>
                <h4 className='config-page-subtitle'>Cấu hình chặn người dùng</h4>
                <div className='config-page-block-user config-page-item'>
                    <div className='config-page-form'>
                        <div className='config-page-form-item'>
                            <label className='config-page-form-item-label' style={{
                                marginRight: '0.5rem'
                            }}>Số thời gian tối thiểu xem 1 trang</label>
                            <input className='config-page-form-item-input-number' type='number' />
                        </div>
                        <div className='config-page-form-item'>
                            <label className='config-page-form-item-label' style={{
                                marginRight: '0.5rem'
                            }}>Số lần tối đa vi phạm</label>
                            <input className='config-page-form-item-input-number' type='number' />
                        </div>
                        <div className='config-page-form-function'>
                            <a href='#' className='config-page-form-function-submit'>Cập nhật</a>
                        </div>
                    </div>
                </div>
            </div>
        );
    }
}

export default ConfigPage;