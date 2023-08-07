import { Meta, StoryObj } from '@storybook/react';

import { Button } from '../Button';
import { withArgs } from 'swr/_internal';

const meta: Meta<typeof Button> = {
  title: 'Actions/Button',
  component: Button,
  tags: ['autodocs']
};

export default meta;
type Story = StoryObj<typeof Button>;

export const DefaultButton: Story = {
  name: 'Default',
  args: {
    children: 'Button'
  },
};

export const PrimarySquareButton: Story = {
  name: 'Squared',
  args: {
    children: 'Button',
    shape: 'square'
  },
};

export const PrimaryRoundedButton: Story = {
  name: 'Rounded',
  args: {
    children: 'Button',
    shape: 'rounded'
  },
};

export const PrimaryPill: Story = {
  name: 'Pill',
  args: {
    children: 'Button',
    shape: 'pill'
  },
};

export const SmallPrimaryButton: Story = {
  name: 'Small',
  args: {
    children: 'Button',
    size: 'small'
  },
};

export const StandardPrimaryButton: Story = {
  name: 'Standard',
  args: {
    children: 'Button',
    size: 'standard'
  },
};

export const LargePrimaryButton: Story = {
  name: 'Large',
  args: {
    children: 'Button',
    size: 'large'
  },
};

export const MassivePrimaryButton: Story = {
  name: 'Massive',
  args: {
    children: 'Button',
    size: 'massive'
  },
};

export const FullwidthPrimaryButton: Story = {
  name: 'Fullwidth',
  args: {
    children: 'Button',
    fullwidth: true
  },
};
